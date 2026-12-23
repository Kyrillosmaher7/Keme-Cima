namespace EyeScenceApp.Application.Features.Recommendations.ImplicitMatrixFactorization;

/// <summary>
/// Initializes user and item latent-factor vectors for implicit matrix factorization.
/// </summary>
public sealed class FactorInitializer
{
    /// <summary>
    /// Initializes item factors using deterministic random values.
    /// </summary>
    public void InitializeItemFactors(
        ImplicitMatrixFactorizationModel model,
        IEnumerable<Guid> digitalContentIds,
        int randomSeed)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(digitalContentIds);

        var random = new Random(randomSeed);

        var scale = 0.01;

        foreach (var digitalContentId in digitalContentIds.Distinct())
        {
            if (digitalContentId == Guid.Empty)
            {
                throw new ArgumentException(
                    "Content ID cannot be empty.",
                    nameof(digitalContentIds));
            }

            var factors = new double[model.NumberOfFeatures];

            for (var feature = 0; feature < factors.Length; feature++)
            {
                factors[feature] =
                    (random.NextDouble() * 2.0 - 1.0) * scale;
            }

            model.SetItemFactor(digitalContentId, factors);
        }
    }
}