namespace EyeScenceApp.Application.Features.Recommendations.ImplicitMatrixFactorization;

/// <summary>
/// Represents a trained implicit-feedback matrix factorization model.
/// Stores the latent factors learned for users and digital content.
/// </summary>
public sealed class ImplicitMatrixFactorizationModel
{
    private readonly Dictionary<string, double[]> _userFactors = new();
    private readonly Dictionary<Guid, double[]> _itemFactors = new();

    public int NumberOfFeatures { get; }

    public IReadOnlyDictionary<string, double[]> UserFactors => _userFactors;

    public IReadOnlyDictionary<Guid, double[]> ItemFactors => _itemFactors;

    public ImplicitMatrixFactorizationModel(int numberOfFeatures)
    {
        if (numberOfFeatures <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(numberOfFeatures),
                "Number of features must be positive.");
        }

        NumberOfFeatures = numberOfFeatures;
    }

    /// <summary>
    /// Calculates the predicted preference for a user-content pair.
    /// </summary>
    public double PredictPreference(string userId, Guid digitalContentId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        if (digitalContentId == Guid.Empty)
            throw new ArgumentException(
                "Content ID cannot be empty.",
                nameof(digitalContentId));

        if (!_userFactors.TryGetValue(userId, out var userVector))
        {
            throw new KeyNotFoundException(
                $"No learned factors found for user '{userId}'.");
        }

        if (!_itemFactors.TryGetValue(digitalContentId, out var itemVector))
        {
            throw new KeyNotFoundException(
                $"No learned factors found for content '{digitalContentId}'.");
        }

        var prediction = 0.0;

        for (var feature = 0; feature < NumberOfFeatures; feature++)
        {
            prediction += userVector[feature] * itemVector[feature];
        }

        return prediction;
    }

    public void SetUserFactor(string userId, double[] factors)
    {
        ValidateFactor(userId, factors, nameof(userId));

        _userFactors[userId] = factors;
    }

    public void SetItemFactor(Guid digitalContentId, double[] factors)
    {
        if (digitalContentId == Guid.Empty)
        {
            throw new ArgumentException(
                "Content ID cannot be empty.",
                nameof(digitalContentId));
        }

        ValidateFactor(digitalContentId, factors, nameof(digitalContentId));

        _itemFactors[digitalContentId] = factors;
    }

    private void ValidateFactor(
        object identifier,
        double[] factors,
        string parameterName)
    {
        ArgumentNullException.ThrowIfNull(factors);

        if (factors.Length != NumberOfFeatures)
        {
            throw new ArgumentException(
                $"Expected {NumberOfFeatures} features, but received {factors.Length}.",
                parameterName);
        }

        if (factors.Any(x => !double.IsFinite(x)))
        {
            throw new ArgumentException(
                "Factor values must be finite.",
                parameterName);
        }
    }
}