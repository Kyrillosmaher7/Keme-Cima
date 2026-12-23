using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using EyeScenceApp.Infrastructure.DbContext;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Infrastructure.Repositories
{
    public class SeriesRepository : GenericRepository<Series>, ISeriesRepository
    {
        #region Field(s)
        private readonly ApplicationDbContext _dbcontext;
        private readonly IRatingRepository _ratingRepository;
        #endregion

        #region Constructor(s)
        public SeriesRepository(ApplicationDbContext context, IRatingRepository ratingRepository) : base(context)
        {
            _dbcontext = context ?? throw new ArgumentNullException(nameof(context), "ApplicationDbContext cannot be null.");
            _ratingRepository = ratingRepository;
        }
        #endregion

        #region Method(s)
        public async Task<IEnumerable<Series?>> GetSeriesByTitleAsync(string title)
        {
            return await _dbcontext.Series
                .Include(s => s.Genres)
                    .ThenInclude(g => g.Genre)

                .Where(s => s.Title.Contains(title.ToLower()))
                .ToListAsync();
        }

        public async Task<IEnumerable<Series?>> GetSeriesByGenreIdAsync(byte genreId)
        {
            if (genreId == 0)
            {
                throw new ArgumentException("Genre ID cannot be zero.", nameof(genreId));
            }

            return await _dbcontext.Series
                                    .Include(sd => sd.Genres)
                                        .ThenInclude(g => g.Genre)

                                   .Where(dg => dg.Genres.Any(genre => genre.GenreId == genreId))
                                   .ToListAsync();
        }


        public async Task<IEnumerable<Series?>> GetTopRatedSeriesAsync(int topCount = 10)
        {
            var Series = await _dbcontext.Series
                                           .Include(m => m.Genres).ThenInclude(g => g.Genre)
                                           .ToListAsync();
            return Series.OrderByDescending(x => x.Rate).ThenByDescending(r => r.RatesCount).Take(topCount);
        }
        public async override Task<IQueryable<Series>> FilterListAsync<TKey>(Expression<Func<Series, TKey>> orderBy, Expression<Func<Series, bool>> searchPredicate = null, bool ascending = true)
        {
            IQueryable<Series> query = _dbContext.Series.Include(sd => sd.Genres).ThenInclude(g => g.Genre);


            if (searchPredicate != null)
            {
                query = query.Where(searchPredicate);
            }

            query = ascending ?
                query.OrderBy(orderBy) :
                query.OrderByDescending(orderBy);

            return await Task.FromResult(query);
        }
        public async override Task<Series?> GetByIdAsync(Guid Id, bool AsTracked = false)
        {
            return AsTracked ? await _dbcontext.Series.Include(sd => sd.Genres).ThenInclude(g => g.Genre)
                                                                    .AsTracking().FirstOrDefaultAsync(sd => sd.Id == Id)
                              :
                                await _dbcontext.Series.Include(sd => sd.Genres).ThenInclude(g => g.Genre)
                                                                    .AsNoTracking().FirstOrDefaultAsync(sd => sd.Id == Id);
        }
        public async override Task<IEnumerable<Series>> GetAllAsync(bool AsTracking = false)
        {
            return AsTracking ? await _dbcontext.Series.Include(sd => sd.Genres).ThenInclude(g => g.Genre)
                                                                    .AsTracking().ToListAsync()
                              :
                                await _dbcontext.Series.Include(sd => sd.Genres).ThenInclude(g => g.Genre)
                                                                    .AsNoTracking().ToListAsync();
        }

        public IQueryable<Series> GetAllseriesList()
        {
            return _dbcontext.Series.Include(s => s.Genres).ThenInclude(genre => genre.Genre).AsNoTracking().AsQueryable();
        }

        public async Task<IEnumerable<Series?>> GetSeriesByGenreIdAsync(int genreId)
        {
            return await _dbcontext.Series.Include(s => s.Genres).ThenInclude(genre => genre.Genre).AsNoTracking().Where(s => s.Genres.Any(g => g.GenreId == genreId)).ToListAsync();
        }

        public async Task<IEnumerable<Series?>> GetNewAddedSeriesAsync(int top_k = 20)
        {

            IQueryable<Series> query = _dbcontext.Series
                                    .Include(sd => sd.Genres)
                                        .ThenInclude(g => g.Genre);


            return await query.OrderByDescending(m => m.ReleaseYear).ThenByDescending(m => m.UploadingDate)
                             .Take(top_k)
                             .ToListAsync();
        }

        #endregion
    }
}
