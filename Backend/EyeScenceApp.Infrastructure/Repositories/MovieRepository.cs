using CloudinaryDotNet;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using EyeScenceApp.Infrastructure.DbContext;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Infrastructure.Repositories
{
    public class MovieRepository : GenericRepository<Movie>, IMovieRepository
    {
        #region Field(s)
        private readonly ApplicationDbContext _dbcontext;
        private readonly IRatingRepository _ratingRepository;
        #endregion

        #region Constructor(s)
        public MovieRepository(ApplicationDbContext context, IRatingRepository ratingRepository) : base(context)
        {
            _dbcontext = context ?? throw new ArgumentNullException(nameof(context), "ApplicationDbContext cannot be null.");
            _ratingRepository = ratingRepository ?? throw new ArgumentNullException(nameof(ratingRepository), "RatingRepository cannot be null.");
        }


        #endregion

        #region Method(s)

        public IQueryable<Movie> GetAllMovies()
        {
            return _dbcontext.Movies.Include(sd => sd.Genres).ThenInclude(g => g.Genre).AsNoTracking().AsQueryable();
        }
        public async override Task<Movie?> GetByIdAsync(Guid id, bool AsTracking = false)
        {
            return AsTracking ?
                                await _dbcontext.Movies.Include(sd => sd.Genres).ThenInclude(g => g.Genre)
                                      .AsTracking().FirstOrDefaultAsync(dg => dg.Id == id && dg is Movie) as Movie
                              : await _dbcontext.Movies.Include(sd => sd.Genres).ThenInclude(g => g.Genre)
                                      .AsNoTracking().FirstOrDefaultAsync(dg => dg.Id == id && dg is Movie) as Movie;
        }

        public async Task<IEnumerable<Movie?>> GetMoviesByGenreIdAsync(byte genreId)
        {
            if (genreId == 0)
            {
                throw new ArgumentException("Genre ID cannot be zero.", nameof(genreId));
            }

            return await _dbcontext.DigitalContents
                                    .Include(sd => sd.Genres)
                                        .ThenInclude(g => g.Genre)

                                   .Where(dg => dg.Genres.Any(genre => genre.GenreId == genreId) && dg is Movie)
                                   .Select(dg => dg as Movie)
                                   .ToListAsync();
        }

        public async Task<IEnumerable<Movie?>> GetMoviesByTitleAsync(string title)
        {
            return await _dbcontext.Movies
                .Include(sd => sd.Genres)
                    .ThenInclude(g => g.Genre)

                .Where(m => m.Title.Contains(title, StringComparison.OrdinalIgnoreCase))
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie?>> GetNewAddedMoviesAsync(int top_k = 20)
        {

            IQueryable<Movie> query = _dbcontext.Movies
                                    .Include(sd => sd.Genres)
                                        .ThenInclude(g => g.Genre);


            return await query.OrderByDescending(m => m.ReleaseYear).ThenByDescending(m => m.UploadingDate)
                             .Take(top_k)
                             .ToListAsync();
        }
        public async Task<IEnumerable<Movie?>> GetMoviesOrderedByReveuesAsync(int topCount = 10)
        {
            return await _dbcontext.Movies
                                             .Include(sd => sd.Genres)
                                                .ThenInclude(g => g.Genre)

                                            .OrderByDescending(sd => sd.Revenues)
                                            .Take(topCount)
                                            .ToListAsync();
        }
        public async Task<IEnumerable<Movie>> GetTopRatedMoviesAsync(int topCount = 10)
        {
            var movies = await _dbcontext.Movies
                                             .Include(sd => sd.Genres)
                                                .ThenInclude(g => g.Genre)
                                            .OrderByDescending(sd => sd.Rate)
                                            .ThenByDescending(m => m.RatesCount)
                                            .Take(topCount)
                                            .ToListAsync();
            return movies;
        }

        #endregion
    }
}
