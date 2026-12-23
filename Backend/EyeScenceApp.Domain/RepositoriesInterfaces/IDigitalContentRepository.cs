using EyeScenceApp.Domain.Bases;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.FiltrationTools;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Domain.RepositoriesInterfaces
{
    public interface IDigitalContentRepository : IGenericRepository<DigitalContent>
    {
        public Task<bool> IsDigitalContentExist(Guid Id);
        public Task<DigitalContent?> GetDigitalContentByIdAsync(Guid Id);
        public IQueryable<DigitalContent> GetDigitalContents();
        public IQueryable<DigitalContent> SearchDigitalContents(string searchTerm);
        public IQueryable<DigitalContent> GetDigitalContentsByGenre(int GenreId);
        public IQueryable<DigitalContent> GetTopRatedDigitalContent();
        public IQueryable<DigitalContent> GetTrendingDigitalContent();
        public IQueryable<DigitalContent> GetNewReleaseDigitalContent();
        public IQueryable<DigitalContent> GetTopRatedDigitalContentInGenre(int genreId);
        public IQueryable<DigitalContent> FilterDigitalContents(DigitalContentFilterDTO filter);
        public Task<IEnumerable<DigitalContent>> GetByIdsAsync(IReadOnlyList<Guid> ids);
    }
}
namespace EyeScenceApp.Domain.FiltrationTools
{
    public enum DigitalContentType
    {
        Movie,
        Series,
        Documentary
    }

    public enum DigitalContentSortBy
    {
        Title,
        ReleaseYear,
        Rate
    }
    public class DigitalContentFilterDTO
    {
        public DigitalContentType? Type { get; set; }
        public int GenreId { get; set; }

        public int? ReleaseYear { get; set; }

        public string? Name { get; set; }

        public double? MinRate { get; set; }

        public double? MaxRate { get; set; }

        public DigitalContentSortBy SortBy { get; set; }
            = DigitalContentSortBy.ReleaseYear;

        public bool Ascending { get; set; } = false;
    }
}