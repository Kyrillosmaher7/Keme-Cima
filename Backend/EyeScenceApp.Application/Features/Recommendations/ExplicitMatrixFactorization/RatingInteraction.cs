
namespace EyeScenceApp.Application.Features.Recommendations.ExplicitMatrixFactorization;

/// <summary>
/// Represents an observed explicit user rating
/// used to train the recommendation model.
/// </summary>
public sealed record RatingInteraction(
    string UserId,
    Guid DigitalContentId,
    double Rating
);
