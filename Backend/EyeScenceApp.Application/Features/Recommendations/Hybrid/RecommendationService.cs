using EyeScenceApp.Application.Commen;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.RepositoriesInterfaces;

namespace EyeScenceApp.Application.Features.Recommendations.Hybrid;

public sealed class RecommendationService : IRecommendationService
{
    private readonly IRecommendationDataReader _reader;
    private readonly IUserContentInteractionRepository _interactions;
    private readonly HybridRecommender _recommender;
    private readonly RecommendationModelStore _store;

    public RecommendationService(
        IRecommendationDataReader reader,
        IUserContentInteractionRepository interactions,
        HybridRecommender recommender,
        RecommendationModelStore store)
    {
        _reader = reader;
        _interactions = interactions;
        _recommender = recommender;
        _store = store;
    }

    public async Task<IReadOnlyList<Guid>> GetRecommendedIdsAsync(string userId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        var model = await _store.GetOrTrainAsync(TrainAsync, cancellationToken: cancellationToken);

        var interactions = await _reader.GetUserInteractionsAsync(userId, cancellationToken);
        var catalog = await _reader.GetCatalogAsync(cancellationToken);

        return _recommender.Rank(model, interactions, catalog);
    }

    public Task<bool> TrackClickAsync(string userId, Guid digitalContentId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        return _interactions.RecordClickAsync(userId, digitalContentId, cancellationToken);
    }

    public Task RetrainAsync(CancellationToken cancellationToken = default) =>
        _store.GetOrTrainAsync(TrainAsync, forceRefresh: true, cancellationToken);

    private async Task<RecommendationModel> TrainAsync(CancellationToken cancellationToken)
    {
        var interactions = await _reader.GetAllInteractionsAsync(cancellationToken);

        // Training is CPU-bound; keep it off the calling request's flow.
        return await Task.Run(() => _recommender.Train(interactions), cancellationToken);
    }
}
