
namespace EyeScenceApp.Application.Features.Recommendations.ImplicitMatrixFactorization;

public sealed class ImplicitFeedbackOptions
{
    public double Alpha { get; set; } = 0.5;

    public double ClickWeight { get; set; } = 1.0;

    public double WatchlistWeight { get; set; } = 2.0;

    public double WatchedWeight { get; set; } = 3.0;

    public double FavoriteWeight { get; set; } = 4.0;

    public double RatingWeight { get; set; } = 3.0;

    public int NumberOfFeatures { get; set; } = 8;

    public int NumberOfIterations { get; set; } = 15;

    public double Regularization { get; set; } = 1.0;

    public int RandomSeed { get; set; } = 42;
}
