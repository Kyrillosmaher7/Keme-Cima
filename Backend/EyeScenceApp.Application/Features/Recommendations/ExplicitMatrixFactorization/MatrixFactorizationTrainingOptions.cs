
namespace EyeScenceApp.Application.Features.Recommendations.ExplicitMatrixFactorization;

/// <summary>
/// Configuration parameters for matrix factorization training.
/// </summary>
public sealed class MatrixFactorizationTrainingOptions
{
    public int NumberOfFeatures { get; init; } = 20;

    public int Epochs { get; init; } = 100;

    public double LearningRate { get; init; } = 0.01;

    public double Regularization { get; init; } = 0.1;

    public int RandomSeed { get; init; } = 42;
}
