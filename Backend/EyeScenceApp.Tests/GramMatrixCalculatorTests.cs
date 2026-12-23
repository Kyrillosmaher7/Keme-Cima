using EyeScenceApp.Application.Features.Recommendations.ImplicitMatrixFactorization;

namespace EyeScenceApp.Tests.Recommendations;

public class GramMatrixCalculatorTests
{
    private readonly GramMatrixCalculator _calculator = new();

    [Fact]
    public void Calculate_ShouldReturnCorrectGramMatrix()
    {
        // Three vectors, each containing two features.
        double[][] vectors =
        [
            [1, 2],
            [3, 4],
            [5, 6]
        ];

        var result = _calculator.Calculate(vectors, 2);

        Assert.Equal(35, result[0, 0]);
        Assert.Equal(44, result[0, 1]);
        Assert.Equal(44, result[1, 0]);
        Assert.Equal(56, result[1, 1]);
    }

    [Fact]
    public void Calculate_ShouldReturnSymmetricMatrix()
    {
        double[][] vectors =
        [
            [0.2, 0.4, 0.6],
            [0.1, 0.3, 0.5]
        ];

        var result = _calculator.Calculate(vectors, 3);

        for (var row = 0; row < 3; row++)
        {
            for (var column = 0; column < 3; column++)
            {
                Assert.Equal(
                    result[row, column],
                    result[column, row],
                    10);
            }
        }
    }

    [Fact]
    public void Calculate_EmptyVectors_ShouldReturnZeroMatrix()
    {
        var result = _calculator.Calculate([], 2);

        Assert.Equal(0, result[0, 0]);
        Assert.Equal(0, result[0, 1]);
        Assert.Equal(0, result[1, 0]);
        Assert.Equal(0, result[1, 1]);
    }

    [Fact]
    public void Calculate_InvalidVectorDimension_ShouldThrow()
    {
        double[][] vectors =
        [
            [1, 2],
            [3, 4, 5]
        ];

        Assert.Throws<ArgumentException>(
            () => _calculator.Calculate(vectors, 2));
    }

    [Fact]
    public void Calculate_NonFiniteFactor_ShouldThrow()
    {
        double[][] vectors =
        [
            [1, double.NaN]
        ];

        Assert.Throws<ArgumentException>(
            () => _calculator.Calculate(vectors, 2));
    }
}