using EyeScenceApp.Application.Features.Recommendations.ExplicitMatrixFactorization;
using EyeScenceApp.Application.Features.Recommendations.ImplicitMatrixFactorization;

namespace EyeScenceApp.Application.Features.Recommendations.Hybrid;

/// <summary>Settings bound from the optional "Recommendations" configuration section.</summary>
public sealed class RecommendationOptions
{
    public const string SectionName = "Recommendations";

    public int RetrainIntervalMinutes { get; set; } = 30;

    public double ImplicitWeight { get; set; } = 0.6;
    public double ExplicitWeight { get; set; } = 0.3;
    public double PopularityWeight { get; set; } = 0.1;

    /// <summary>Ratings a user needs before the explicit model gets its full weight.</summary>
    public int RatingsForFullExplicitWeight { get; set; } = 5;

    /// <summary>Ratings below this are treated as a dislike, not as positive feedback.</summary>
    public double PositiveRatingThreshold { get; set; } = 3.0;

    public ImplicitFeedbackOptions Implicit { get; set; } = new();
    public MatrixFactorizationTrainingOptions Explicit { get; set; } = new();
}
