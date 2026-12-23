namespace EyeScenceApp.Application.Features.Recommendations.Hybrid;

/// <summary>
/// Holds the latest trained model (singleton). Requests read it without locking;
/// only one training run happens at a time.
/// </summary>
public sealed class RecommendationModelStore
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private volatile RecommendationModel? _current;

    public RecommendationModel? Current => _current;

    /// <summary>Returns the current model, training it first if there is none or a refresh is forced.</summary>
    public async Task<RecommendationModel> GetOrTrainAsync(
        Func<CancellationToken, Task<RecommendationModel>> train,
        bool forceRefresh = false,
        CancellationToken cancellationToken = default)
    {
        if (!forceRefresh && _current is { } ready)
            return ready;

        await _gate.WaitAsync(cancellationToken);
        try
        {
            if (!forceRefresh && _current is { } trained)
                return trained;

            return _current = await train(cancellationToken);
        }
        finally
        {
            _gate.Release();
        }
    }
}
