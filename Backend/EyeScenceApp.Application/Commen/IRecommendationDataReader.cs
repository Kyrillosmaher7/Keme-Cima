using EyeScenceApp.Application.Features.Recommendations.Hybrid;
using EyeScenceApp.Domain.Entities;

namespace EyeScenceApp.Application.Commen;

/// <summary>
/// Reads explicit ratings and implicit signals as a single interaction stream.
/// </summary>
public interface IRecommendationDataReader
{
    Task<IReadOnlyList<UserContentInteraction>> GetAllInteractionsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UserContentInteraction>> GetUserInteractionsAsync(string userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CatalogItem>> GetCatalogAsync(CancellationToken cancellationToken = default);
}
