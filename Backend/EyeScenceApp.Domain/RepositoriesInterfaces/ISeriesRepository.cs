using EyeScenceApp.Domain.Bases;
using EyeScenceApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Domain.RepositoriesInterfaces
{
    public interface ISeriesRepository : IGenericRepository<Series>
    {
        public IQueryable<Series> GetAllseriesList();
        public Task<IEnumerable<Series?>> GetSeriesByTitleAsync(string title);
        public Task<IEnumerable<Series?>> GetSeriesByGenreIdAsync(int genreId);
        public Task<IEnumerable<Series?>> GetNewAddedSeriesAsync(int top_k = 20);
        public Task<IEnumerable<Series?>> GetTopRatedSeriesAsync(int topCount = 10);
    }
}
