
namespace EyeScenceApp.Application.Features.Recommendations.ImplicitMatrixFactorization;

/// <summary>
/// Solves symmetric positive-definite linear systems Ax = b
/// using Cholesky decomposition.
/// </summary>
public class LinearSystemSolver
{
    private const double SymmetryTolerance = 1e-10;

    public double[] Solve(double[,] matrix, double[] rightHandSide)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        ArgumentNullException.ThrowIfNull(rightHandSide);

        var size = matrix.GetLength(0);

        if (size == 0 || matrix.GetLength(1) != size)
        {
            throw new ArgumentException(
                "The coefficient matrix must be a non-empty square matrix.",
                nameof(matrix));
        }

        if (rightHandSide.Length != size)
        {
            throw new ArgumentException(
                "The right-hand side vector must match the matrix dimensions.",
                nameof(rightHandSide));
        }

        ValidateFiniteValues(matrix, rightHandSide);
        ValidateSymmetry(matrix, size);

        // A = L * L^T
        var lower = Decompose(matrix, size);

        // Solve L * y = b
        var intermediate = ForwardSubstitution(
            lower,
            rightHandSide,
            size);

        // Solve L^T * x = y
        return BackwardSubstitution(
            lower,
            intermediate,
            size);
    }

    private static double[,] Decompose(double[,] matrix, int size)
    {
        var lower = new double[size, size];

        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column <= row; column++)
            {
                var sum = matrix[row, column];

                for (var k = 0; k < column; k++)
                {
                    sum -= lower[row, k] * lower[column, k];
                }

                if (row == column)
                {
                    if (sum <= 0 || !double.IsFinite(sum))
                    {
                        throw new ArgumentException(
                            "The matrix must be positive definite.",
                            nameof(matrix));
                    }

                    lower[row, column] = Math.Sqrt(sum);
                }
                else
                {
                    lower[row, column] =
                        sum / lower[column, column];
                }
            }
        }

        return lower;
    }

    private static double[] ForwardSubstitution(
        double[,] lower,
        double[] rightHandSide,
        int size)
    {
        var result = new double[size];

        for (var row = 0; row < size; row++)
        {
            var sum = rightHandSide[row];

            for (var column = 0; column < row; column++)
            {
                sum -= lower[row, column] * result[column];
            }

            result[row] = sum / lower[row, row];
        }

        return result;
    }

    private static double[] BackwardSubstitution(
        double[,] lower,
        double[] rightHandSide,
        int size)
    {
        var result = new double[size];

        for (var row = size - 1; row >= 0; row--)
        {
            var sum = rightHandSide[row];

            for (var column = row + 1; column < size; column++)
            {
                // L^T[row, column] = L[column, row]
                sum -= lower[column, row] * result[column];
            }

            result[row] = sum / lower[row, row];
        }

        return result;
    }

    private static void ValidateSymmetry(double[,] matrix, int size)
    {
        for (var row = 0; row < size; row++)
        {
            for (var column = row + 1; column < size; column++)
            {
                var difference = Math.Abs(
                    matrix[row, column] - matrix[column, row]);

                var scale = Math.Max(
                    1.0,
                    Math.Max(
                        Math.Abs(matrix[row, column]),
                        Math.Abs(matrix[column, row])));

                if (difference > SymmetryTolerance * scale)
                {
                    throw new ArgumentException(
                        "The matrix must be symmetric.",
                        nameof(matrix));
                }
            }
        }
    }

    private static void ValidateFiniteValues(
        double[,] matrix,
        double[] rightHandSide)
    {
        foreach (var value in matrix)
        {
            if (!double.IsFinite(value))
            {
                throw new ArgumentException(
                    "The matrix must contain only finite values.",
                    nameof(matrix));
            }
        }

        foreach (var value in rightHandSide)
        {
            if (!double.IsFinite(value))
            {
                throw new ArgumentException(
                    "The right-hand side must contain only finite values.",
                    nameof(rightHandSide));
            }
        }
    }
}
