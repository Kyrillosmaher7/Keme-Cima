namespace EyeScenceApp.Application.IServices;

public interface IRecommendationService
{
    /// <summary>All recommendable content ids for the user, best first.</summary>
    Task<IReadOnlyList<Guid>> GetRecommendedIdsAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>Records an implicit click. Returns false when the content does not exist.</summary>
    Task<bool> TrackClickAsync(string userId, Guid digitalContentId, CancellationToken cancellationToken = default);

    Task RetrainAsync(CancellationToken cancellationToken = default);
}
