
using EyeScenceApp.Application.Commen;
using EyeScenceApp.Application.DTOs.DigitalContent;

using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Infrastructure.DbContext;
using Microsoft.EntityFrameworkCore;

namespace EyeScenceApp.Infrastructure.VectorDb.Indexing
{
    public sealed class DigitalContentEmbeddingDataReader : IDigitalContentEmbeddingDataReader
    {
        private readonly ApplicationDbContext _dbContext;

        public DigitalContentEmbeddingDataReader(
            ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<DigitalContentEmbeddingData>> GetBatchAsync(
            Guid? lastProcessedId,
            int batchSize,
            CancellationToken cancellationToken = default)
        {
            // 1. Load the main digital content records.
            var query = _dbContext.DigitalContents
                .AsNoTracking()
                .AsQueryable();

            if (lastProcessedId.HasValue)
            {
                query = query.Where(
                    x => x.Id.CompareTo(lastProcessedId.Value) > 0);
            }

            var contentRows = await query
                .OrderBy(x => x.Id)
                .Take(batchSize)
                .Select(x => new
                {
                    x.Id,
                    x.Title,
                    x.ShortDescription,
                    x.CountryOfOrigin,
                    x.ReleaseYear,
                    x.DurationByMinutes,

                    ContentType =
                        x is Movie ? "Movie" :
                        x is Series ? "Series" :
                        x is SingleDocumentary ? "Documentary" :
                        "DigitalContent"
                })
                .ToListAsync(cancellationToken);

            if (contentRows.Count == 0)
                return new List<DigitalContentEmbeddingData>();

            var contentIds = contentRows
                .Select(x => x.Id)
                .ToList();

            // 2. Load genres independently.
            var genreRows = await _dbContext.DigitalContentGenres
                .AsNoTracking()
                .Where(x => contentIds.Contains(x.DigitalContentId))
                .Select(x => new
                {
                    x.DigitalContentId,
                    GenreName = x.Genre.NameAr
                })
                .ToListAsync(cancellationToken);

            // 3. Load contributors independently.
            var contributorRows = await _dbContext.WorksOn.Include(w=>w.Celebrity).Include(w=>w.Role).ThenInclude(r=>r.Department)
                .AsNoTracking()
                .Where(x => contentIds.Contains(x.DigitalContentId))
                .Select(x => new
                {
                    x.DigitalContentId,

                    Name =
                        (x.Celebrity.FirstName + " " +
                        (x.Celebrity.MiddleName ?? "") + " " +
                        (x.Celebrity.LastName ?? "")).Trim(),

                    Role =
                        x.RoleName != null && x.RoleName != ""
                            ? x.RoleName
                            : x.Role.Name,

                    Department = x.Role.Department.Name,

                    x.DisplayOrder
                })
                .ToListAsync(cancellationToken);

            // 4. Assemble the final DTOs in memory.
            var result = contentRows.Select(content =>
                new DigitalContentEmbeddingData
                {
                    Id = content.Id,
                    Title = content.Title,
                    ShortDescription = content.ShortDescription,

                    CountryOfOrigin = content.CountryOfOrigin
                        .ToString()
                        .Replace('_', ' '),

                    ReleaseYear = content.ReleaseYear,
                    DurationByMinutes = content.DurationByMinutes,
                    ContentType = content.ContentType,

                    Genres = genreRows
                        .Where(x => x.DigitalContentId == content.Id)
                        .Select(x => x.GenreName)
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .ToList(),

                    Contributors = contributorRows
                        .Where(x => x.DigitalContentId == content.Id)
                        .OrderBy(x => x.DisplayOrder)
                        .Select(x => new DigitalContentContributorData
                        {
                            Name = x.Name,
                            Role = x.Role,
                            Department = x.Department,
                            DisplayOrder = x.DisplayOrder
                        })
                        .ToList()
                })
                .ToList();

            return result;
        }
    }
}
