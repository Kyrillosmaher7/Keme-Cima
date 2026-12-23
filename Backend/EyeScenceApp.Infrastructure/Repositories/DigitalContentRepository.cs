using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.FiltrationTools;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using EyeScenceApp.Infrastructure.DbContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace EyeScenceApp.Infrastructure.Repositories
{
    public class DigitalContentRepository : GenericRepository<DigitalContent>, IDigitalContentRepository
    {
        private readonly ApplicationDbContext _context;

        public DigitalContentRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<bool> IsDigitalContentExist(Guid Id) => await _context.DigitalContents.AnyAsync(dc => dc.Id == Id);
        public async Task<DigitalContent?> GetDigitalContentByIdAsync(Guid Id)
        {
            return await _context.DigitalContents
                                    .Include(dc => dc.Genres).ThenInclude(g => g.Genre)
                                    .AsTracking()
                                    .FirstOrDefaultAsync(dc => dc.Id == Id);
        }

        public IQueryable<DigitalContent> GetDigitalContents()
        {
            var query = _dbContext.DigitalContents.Include(dc => dc.Genres).ThenInclude(g => g.Genre);
            return query;
        }
        public async Task<IEnumerable<DigitalContent>> GetByIdsAsync(IReadOnlyList<Guid> ids)
        {
            var digitalContents = await _dbContext.DigitalContents.
                                           Include(dc => dc.Genres)
                                            .ThenInclude(g => g.Genre)
                                           .Where(dc => ids.Contains(dc.Id)).ToListAsync();
            return digitalContents;
        }

        public IQueryable<DigitalContent> SearchDigitalContents(string Search)
        {
            IQueryable<DigitalContent> query = _dbContext.DigitalContents
                .Include(dc => dc.Genres)
                .ThenInclude(g => g.Genre);

            if (!string.IsNullOrWhiteSpace(Search))
            {
                query = query.Where(
                    dc => dc.Title.Contains(Search) ||
                          dc.ShortDescription.Contains(Search)
                );
            }

            return query;
        }
        public IQueryable<DigitalContent> GetDigitalContentsByGenre(int GenreId)
        {
            var query = _dbContext.DigitalContents
                                        .Include(dc => dc.Genres).ThenInclude(genres => genres.Genre)
                                        .Where(dc => dc.Genres.Any(genre => genre.GenreId == GenreId));

            return query;
        }

        public IQueryable<DigitalContent> GetTopRatedDigitalContentInGenre(int genreId)
        {
            return _dbContext.DigitalContents
                .AsNoTracking()
                .Include(dc => dc.Genres).ThenInclude(genres => genres.Genre)
                .Where(dc => dc.Genres.Any(dcg => dcg.GenreId == genreId))
                .OrderByDescending(dc => dc.Rate)
                .ThenByDescending(dc => dc.RatesCount);
        }

        public IQueryable<DigitalContent> GetTopRatedDigitalContent()
        {
            return _context.DigitalContents
                        .Where(dc => dc.RatesCount > 0)
                        .OrderByDescending(dc => dc.Rate)
                        .ThenByDescending(dc => dc.RatesCount);
        }

        public IQueryable<DigitalContent> GetTrendingDigitalContent()
        {
            return _context.DigitalContents
                .Where(dc => dc.RatesCount > 0)
                .OrderByDescending(dc => dc.RatesCount)
                .ThenByDescending(dc => dc.Rate);
        }

        public IQueryable<DigitalContent> GetNewReleaseDigitalContent()
        {
            return _context.DigitalContents
                .OrderByDescending(dc => dc.ReleaseYear).ThenByDescending(dc => dc.UploadingDate);
        }

        // public async Task<bool> AddToDigitalContentCrewAsync(DigitalContent digitalContent, Crew crewMember)
        // {
        //     if (digitalContent == null || crewMember == null)
        //     {
        //         throw new ArgumentNullException("DigitalContent or CrewMember cannot be null.");
        //     }

        //     var workOn = new WorksOn
        //     {
        //         DigitalContentId = digitalContent.Id,
        //         CrewId = crewMember.Id
        //     };

        //     _dbContext.WorksOn.Add(workOn);
        //     return await _dbContext.SaveChangesAsync() > 0;
        // }

        // public async Task<bool> RemoveFromDigitalContentCrewAsync(Guid digitalContentId, Guid crewMemberId)
        // {
        //     var workOn = await _dbContext.WorksOn
        //         .FirstOrDefaultAsync(w => w.DigitalContentId == digitalContentId && w.CrewId == crewMemberId);
        //     if (workOn == null)
        //     {
        //         return false; // No such relationship exists
        //     }
        //     _dbContext.WorksOn.Remove(workOn);
        //     return await _dbContext.SaveChangesAsync() > 0;

        // }

        // public async Task<Crew?> GetCrewAsync(Guid crewId, bool AsTracked = false)
        // {
        //     var query = _dbContext.Crews
        //                               .Include(a => a.Images).ThenInclude(i => i.Image)
        //                               .Include(a => a.WorksOn)
        //                               .AsQueryable();

        //     if (!AsTracked)
        //         query = query.AsNoTracking();

        //     var result = await query.FirstOrDefaultAsync(a => a.Id == crewId);
        //     return result;
        // }

        public IQueryable<DigitalContent> FilterDigitalContents(DigitalContentFilterDTO filter)
        {
            IQueryable<DigitalContent> query = _dbContext.DigitalContents.Include(dc => dc.Genres).ThenInclude(genres => genres.Genre).AsNoTracking();

            // 1. Filter by content type
            if (filter.Type.HasValue)
            {
                query = filter.Type.Value switch
                {
                    DigitalContentType.Movie =>
                        query.OfType<Movie>(),

                    DigitalContentType.Series =>
                        query.OfType<Series>(),

                    DigitalContentType.Documentary =>
                        query.OfType<SingleDocumentary>(),

                    _ => query
                };
            }
            // 2. Filter By genre 
            if (filter.GenreId > 0)
            {
                query = query.Where(dc => dc.Genres.Any(g => g.Genre.Id == filter.GenreId));
            }
            // 3. Filter by release year
            if (filter.ReleaseYear.HasValue)
            {
                query = query.Where(dc =>
                    dc.ReleaseYear == filter.ReleaseYear.Value);
            }

            // 4. Search by title
            if (!string.IsNullOrWhiteSpace(filter.Name))
            {
                string searchName = filter.Name.Trim();

                query = query.Where(dc =>
                    dc.Title.Contains(searchName));
            }

            // 5. Filter by minimum rate
            if (filter.MinRate.HasValue)
            {
                query = query.Where(dc => dc.Rate >= filter.MinRate);
            }

            // 6. Filter by maximum rate
            if (filter.MaxRate.HasValue)
            {
                query = query.Where(dc =>
                    dc.Rate <= filter.MaxRate.Value);
            }

            // 7. Sorting
            query = filter.SortBy switch
            {
                DigitalContentSortBy.Title =>
                    filter.Ascending
                        ? query.OrderBy(dc => dc.Title)
                        : query.OrderByDescending(dc => dc.Title),

                DigitalContentSortBy.ReleaseYear =>
                    filter.Ascending
                        ? query.OrderBy(dc => dc.ReleaseYear)
                        : query.OrderByDescending(dc => dc.ReleaseYear),

                DigitalContentSortBy.Rate =>
                    filter.Ascending
                        ? query.OrderBy(dc => dc.Rate)
                        : query.OrderByDescending(dc => dc.Rate),

                _ => query.OrderByDescending(dc => dc.ReleaseYear)
            };

            return query;
        }

    }
}



