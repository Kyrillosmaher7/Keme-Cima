using EyeScenceApp.Application.Features.Recommendations.ImplicitMatrixFactorization;

namespace EyeScenceApp.Tests.Recommendations;

public class FactorInitializerTests
{
    [Fact]
    public void InitializeItemFactors_ShouldCreateFactorsForEveryContent()
    {
        var model = new ImplicitMatrixFactorizationModel(3);

        var contentIds = new[]
        {
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid()
        };

        var initializer = new FactorInitializer();

        initializer.InitializeItemFactors(model, contentIds, 42);

        Assert.Equal(3, model.ItemFactors.Count);

        foreach (var factors in model.ItemFactors.Values)
        {
            Assert.Equal(3, factors.Length);
        }
    }

    [Fact]
    public void InitializeItemFactors_SameSeed_ShouldProduceSameFactors()
    {
        var contentIds = new[]
        {
            Guid.NewGuid(),
            Guid.NewGuid()
        };

        var initializer = new FactorInitializer();

        var firstModel = new ImplicitMatrixFactorizationModel(3);
        var secondModel = new ImplicitMatrixFactorizationModel(3);

        initializer.InitializeItemFactors(firstModel, contentIds, 42);
        initializer.InitializeItemFactors(secondModel, contentIds, 42);

        foreach (var contentId in contentIds)
        {
            Assert.Equal(
                firstModel.ItemFactors[contentId],
                secondModel.ItemFactors[contentId]);
        }
    }

    [Fact]
    public void InitializeItemFactors_EmptyContentId_ShouldThrow()
    {
        var model = new ImplicitMatrixFactorizationModel(3);
        var initializer = new FactorInitializer();

        Assert.Throws<ArgumentException>(
            () => initializer.InitializeItemFactors(
                model,
                [Guid.Empty],
                42));
    }
}