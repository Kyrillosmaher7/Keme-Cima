using EyeScenceApp.Application.DTOs.DigitalContent;

namespace EyeScenceApp.Application.Features.SimilaritySearch.Interfaces
{
    public interface IDigitalContentSimilaritySearchService
    {
        Task<IReadOnlyList<DigitalContentSimilarityMatch>> GetSimilarContentAsync(
            Guid digitalContentId,
            int limit = 10,
            CancellationToken cancellationToken = default
        );
        Task<IReadOnlyList<DigitalContentSimilarityMatch>> SearchAsync(
            string query,
            int limit = 10,
            CancellationToken cancellationToken = default
        );
    }
}