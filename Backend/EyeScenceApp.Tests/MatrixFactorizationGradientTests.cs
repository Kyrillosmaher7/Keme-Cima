
using EyeScenceApp.Application.Features.Recommendations.ExplicitMatrixFactorization;
using Xunit;

namespace EyeScenceApp.Tests.Recommendations;

public class MatrixFactorizationGradientTests
{
    private const double Epsilon = 0.000001;
    private const double Tolerance = 0.00001;

    private readonly Guid _contentId =
        Guid.Parse("11111111-1111-1111-1111-111111111111");

    private List<RatingInteraction> CreateInteractions()
    {
        return new List<RatingInteraction>
        {
            new("user-1", _contentId, 4.0)
        };
    }

    private MatrixFactorizationModel CreateModel()
    {
        return new MatrixFactorizationModel
        {
            NumberOfFeatures = 1,
            GlobalMean = 3.5,

            UserFactors = new Dictionary<string, double[]>
            {
                ["user-1"] = new[] { 0.4 }
            },

            ItemFactors = new Dictionary<Guid, double[]>
            {
                [_contentId] = new[] { 0.7 }
            },

            UserBiases = new Dictionary<string, double>
            {
                ["user-1"] = 0.2
            },

            ItemBiases = new Dictionary<Guid, double>
            {
                [_contentId] = -0.1
            }
        };
    }

    private static MatrixFactorizationModel Clone(
        MatrixFactorizationModel model)
    {
        return new MatrixFactorizationModel
        {
            NumberOfFeatures = model.NumberOfFeatures,
            GlobalMean = model.GlobalMean,

            UserFactors = model.UserFactors.ToDictionary(
                x => x.Key,
                x => (double[])x.Value.Clone()),

            ItemFactors = model.ItemFactors.ToDictionary(
                x => x.Key,
                x => (double[])x.Value.Clone()),

            UserBiases = new Dictionary<string, double>(
                model.UserBiases),

            ItemBiases = new Dictionary<Guid, double>(
                model.ItemBiases)
        };
    }

    private double CalculateNumericalGradient(
        MatrixFactorizationModel model,
        List<RatingInteraction> interactions,
        Func<MatrixFactorizationModel, double> getParameter,
        Action<MatrixFactorizationModel, double> setParameter)
    {
        var plusModel = Clone(model);
        var minusModel = Clone(model);

        var originalValue = getParameter(model);

        setParameter(plusModel, originalValue + Epsilon);
        setParameter(minusModel, originalValue - Epsilon);
        var costFunction = new CostFunction();

        var plusCost = costFunction.Calculate( plusModel, interactions , regularization: 0.1);

        var minusCost = costFunction.Calculate(minusModel, interactions, regularization: 0.1   );

        return (plusCost - minusCost) / (2 * Epsilon);
    }

    private void AssertGradient(
        double analyticalGradient,
        double numericalGradient)
    {
        Assert.True(
            Math.Abs(analyticalGradient - numericalGradient) < Tolerance,
            $"Analytical: {analyticalGradient}, " +
            $"Numerical: {numericalGradient}");
    }

    [Fact]
    public void UserFactorGradient_ShouldMatchNumericalGradient()
    {
        var model = CreateModel();
        var interactions = CreateInteractions();

        const double lambda = 0.1;

        var userFactor = model.UserFactors["user-1"][0];
        var itemFactor = model.ItemFactors[_contentId][0];

        var prediction =
            model.GlobalMean
            + model.UserBiases["user-1"]
            + model.ItemBiases[_contentId]
            + userFactor * itemFactor;

        var error = prediction - interactions[0].Rating;

        var analyticalGradient =
            error * itemFactor + lambda * userFactor;

        var numericalGradient = CalculateNumericalGradient(
            model,
            interactions,
            m => m.UserFactors["user-1"][0],
            (m, value) => m.UserFactors["user-1"][0] = value);

        AssertGradient(analyticalGradient, numericalGradient);
    }

    [Fact]
    public void ItemFactorGradient_ShouldMatchNumericalGradient()
    {
        var model = CreateModel();
        var interactions = CreateInteractions();

        const double lambda = 0.1;

        var userFactor = model.UserFactors["user-1"][0];
        var itemFactor = model.ItemFactors[_contentId][0];

        var prediction =
            model.GlobalMean
            + model.UserBiases["user-1"]
            + model.ItemBiases[_contentId]
            + userFactor * itemFactor;

        var error = prediction - interactions[0].Rating;

        var analyticalGradient =
            error * userFactor + lambda * itemFactor;

        var numericalGradient = CalculateNumericalGradient(
            model,
            interactions,
            m => m.ItemFactors[_contentId][0],
            (m, value) => m.ItemFactors[_contentId][0] = value);

        AssertGradient(analyticalGradient, numericalGradient);
    }

    [Fact]
    public void UserBiasGradient_ShouldMatchNumericalGradient()
    {
        var model = CreateModel();
        var interactions = CreateInteractions();

        const double lambda = 0.1;

        var userFactor = model.UserFactors["user-1"][0];
        var itemFactor = model.ItemFactors[_contentId][0];

        var prediction =
            model.GlobalMean
            + model.UserBiases["user-1"]
            + model.ItemBiases[_contentId]
            + userFactor * itemFactor;

        var error = prediction - interactions[0].Rating;

        var userBias = model.UserBiases["user-1"];

        var analyticalGradient =
            error + lambda * userBias;

        var numericalGradient = CalculateNumericalGradient(
            model,
            interactions,
            m => m.UserBiases["user-1"],
            (m, value) => m.UserBiases["user-1"] = value);

        AssertGradient(analyticalGradient, numericalGradient);
    }

    [Fact]
    public void ItemBiasGradient_ShouldMatchNumericalGradient()
    {
        var model = CreateModel();
        var interactions = CreateInteractions();

        const double lambda = 0.1;

        var userFactor = model.UserFactors["user-1"][0];
        var itemFactor = model.ItemFactors[_contentId][0];

        var prediction =
            model.GlobalMean
            + model.UserBiases["user-1"]
            + model.ItemBiases[_contentId]
            + userFactor * itemFactor;

        var error = prediction - interactions[0].Rating;

        var itemBias = model.ItemBiases[_contentId];

        var analyticalGradient =
            error + lambda * itemBias;

        var numericalGradient = CalculateNumericalGradient(
            model,
            interactions,
            m => m.ItemBiases[_contentId],
            (m, value) => m.ItemBiases[_contentId] = value);

        AssertGradient(analyticalGradient, numericalGradient);
    }
}
