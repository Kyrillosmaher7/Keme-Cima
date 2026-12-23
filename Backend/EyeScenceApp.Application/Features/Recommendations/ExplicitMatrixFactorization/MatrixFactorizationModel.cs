
namespace EyeScenceApp.Application.Features.Recommendations.ExplicitMatrixFactorization;

/// <summary>
/// Stores the learned parameters of a matrix
/// factorization recommendation model.
/// </summary>
public sealed class MatrixFactorizationModel
{
    public Dictionary<string, double[]> UserFactors { get; init; } = new();

    public Dictionary<Guid, double[]> ItemFactors { get; init; } = new();

    /// <summary>
    /// User-specific rating tendencies.
    /// </summary>
    public Dictionary<string, double> UserBiases { get; init; } = new();

    /// <summary>
    /// Movie-specific rating tendencies.
    /// </summary>
    public Dictionary<Guid, double> ItemBiases { get; init; } = new();

    /// <summary>
    /// Average rating across the training dataset.
    /// </summary>
    public double GlobalMean { get; init; }

    public int NumberOfFeatures { get; init; }
}
