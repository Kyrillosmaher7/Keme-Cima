
using EyeScenceApp.Application.Features.Recommendations.ImplicitMatrixFactorization;
using Xunit;

namespace EyeScenceApp.Tests.Recommendations;

public class MatrixFactorizationLinearSystemSolverTests
{
    private readonly LinearSystemSolver _solver = new();

    [Fact]
    public void Solve_TwoByTwoMatrix_ShouldReturnCorrectSolution()
    {
        // 4x + 2y = 6
        // 2x + 3y = 5

        double[,] matrix =
        {
            { 4, 2 },
            { 2, 3 }
        };

        double[] rightHandSide = { 6, 5 };

        var result = _solver.Solve(matrix, rightHandSide);

        Assert.Equal(1.0, result[0], 10);
        Assert.Equal(1.0, result[1], 10);
    }

    [Fact]
    public void Solve_ThreeByThreeMatrix_ShouldSatisfyOriginalSystem()
    {
        double[,] matrix =
        {
            { 4, 1, 1 },
            { 1, 3, 0 },
            { 1, 0, 2 }
        };

        double[] rightHandSide = { 9, 7, 5 };

        var result = _solver.Solve(matrix, rightHandSide);

        // Verify A * x = b.
        for (var row = 0; row < 3; row++)
        {
            var calculated = 0.0;

            for (var column = 0; column < 3; column++)
            {
                calculated += matrix[row, column] * result[column];
            }

            Assert.Equal(rightHandSide[row], calculated, 10);
        }
    }

    [Fact]
    public void Solve_ShouldNotModifyInputMatrix()
    {
        double[,] matrix =
        {
            { 4, 2 },
            { 2, 3 }
        };

        double[] rightHandSide = { 6, 5 };

        var originalMatrix = (double[,])matrix.Clone();
        var originalRightHandSide = (double[])rightHandSide.Clone();

        _solver.Solve(matrix, rightHandSide);

        Assert.Equal(originalMatrix, matrix);
        Assert.Equal(originalRightHandSide, rightHandSide);
    }

    [Fact]
    public void Solve_NonSquareMatrix_ShouldThrow()
    {
        double[,] matrix =
        {
            { 1, 2, 3 },
            { 4, 5, 6 }
        };

        double[] rightHandSide = { 1, 2 };

        Assert.Throws<ArgumentException>(
            () => _solver.Solve(matrix, rightHandSide));
    }

    [Fact]
    public void Solve_NonSymmetricMatrix_ShouldThrow()
    {
        double[,] matrix =
        {
            { 4, 2 },
            { 1, 3 }
        };

        double[] rightHandSide = { 6, 5 };

        Assert.Throws<ArgumentException>(
            () => _solver.Solve(matrix, rightHandSide));
    }

    [Fact]
    public void Solve_NonPositiveDefiniteMatrix_ShouldThrow()
    {
        double[,] matrix =
        {
            { 1, 2 },
            { 2, 1 }
        };

        double[] rightHandSide = { 3, 3 };

        Assert.Throws<ArgumentException>(
            () => _solver.Solve(matrix, rightHandSide));
    }
}
