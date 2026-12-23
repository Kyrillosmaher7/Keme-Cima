namespace EyeScenceApp.Application.Features.Recommendations.ImplicitMatrixFactorization;

/// <summary>
/// Calculates Gram matrices from latent-factor vectors.
/// </summary>
public sealed class GramMatrixCalculator
{
    /// <summary>
    /// Calculates the Gram matrix G = F^T * F.
    /// Each input vector represents one row of F.
    /// </summary>
    public double[,] Calculate(
        IEnumerable<double[]> factorVectors,
        int numberOfFeatures)
    {
        ArgumentNullException.ThrowIfNull(factorVectors);

        if (numberOfFeatures <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(numberOfFeatures),
                "Number of features must be positive.");
        }

        var gramMatrix = new double[numberOfFeatures, numberOfFeatures];

        foreach (var factors in factorVectors)
        {
            ArgumentNullException.ThrowIfNull(factors);

            if (factors.Length != numberOfFeatures)
            {
                throw new ArgumentException(
                    $"Expected {numberOfFeatures} features, but received {factors.Length}.",
                    nameof(factorVectors));
            }

            for (var row = 0; row < numberOfFeatures; row++)
            {
                if (!double.IsFinite(factors[row]))
                {
                    throw new ArgumentException(
                        "Factor values must be finite.",
                        nameof(factorVectors));
                }

                for (var column = row; column < numberOfFeatures; column++)
                {
                    gramMatrix[row, column] +=
                        factors[row] * factors[column];
                }
            }
        }

        // Mirror the upper triangle to guarantee symmetry.
        for (var row = 0; row < numberOfFeatures; row++)
        {
            for (var column = row + 1; column < numberOfFeatures; column++)
            {
                gramMatrix[column, row] = gramMatrix[row, column];
            }
        }

        return gramMatrix;
    }
}