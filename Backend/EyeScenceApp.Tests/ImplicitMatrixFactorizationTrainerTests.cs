using EyeScenceApp.Application.Features.Recommendations.ImplicitMatrixFactorization;

namespace EyeScenceApp.Tests.Recommendations;

public class ImplicitMatrixFactorizationTrainerTests
{
    private static ImplicitInteractionDataset CreateDataset()
    {
        var item1 = Guid.NewGuid();
        var item2 = Guid.NewGuid();

        return new ImplicitInteractionDataset(
        [
            new ImplicitUserItemPreference(
                "user-1", item1, 1.0, 5.0),

            new ImplicitUserItemPreference(
                "user-1", item2, 1.0, 2.0),

            new ImplicitUserItemPreference(
                "user-2", item1, 1.0, 3.0)
        ]);
    }

    private static ImplicitMatrixFactorizationTrainer CreateTrainer(
        int randomSeed = 42)
    {
        var options = new ImplicitFeedbackOptions
        {
            NumberOfFeatures = 3,
            NumberOfIterations = 10,
            Regularization = 0.1,
            RandomSeed = randomSeed
        };

        var solver = new LinearSystemSolver();

        return new ImplicitMatrixFactorizationTrainer(
            options,
            new FactorInitializer(),
            new GramMatrixCalculator(),
            new UserFactorUpdater(solver),
            new ItemFactorUpdater(solver));
    }

    [Fact]
    public void Train_ShouldLearnFactorsForAllUsersAndItems()
    {
        var dataset = CreateDataset();
        var trainer = CreateTrainer();

        var model = trainer.Train(dataset);

        Assert.Equal(2, model.UserFactors.Count);
        Assert.Equal(2, model.ItemFactors.Count);

        Assert.Contains("user-1", model.UserFactors.Keys);
        Assert.Contains("user-2", model.UserFactors.Keys);

        Assert.Equal(3, model.NumberOfFeatures);

        Assert.All(
            model.UserFactors.Values,
            factors => Assert.Equal(3, factors.Length));

        Assert.All(
            model.ItemFactors.Values,
            factors => Assert.Equal(3, factors.Length));
    }

    [Fact]
    public void Train_ShouldProduceFinitePredictions()
    {
        var dataset = CreateDataset();
        var trainer = CreateTrainer();

        var model = trainer.Train(dataset);

        foreach (var preference in dataset.Preferences)
        {
            var prediction = model.PredictPreference(
                preference.UserId,
                preference.DigitalContentId);

            Assert.True(double.IsFinite(prediction));
        }
    }

    [Fact]
    public void Train_SameSeed_ShouldProduceSameFactors()
    {
        var dataset = CreateDataset();

        var firstModel = CreateTrainer(42).Train(dataset);
        var secondModel = CreateTrainer(42).Train(dataset);

        foreach (var userId in firstModel.UserFactors.Keys)
        {
            Assert.Equal(
                firstModel.UserFactors[userId],
                secondModel.UserFactors[userId]);
        }

        foreach (var contentId in firstModel.ItemFactors.Keys)
        {
            Assert.Equal(
                firstModel.ItemFactors[contentId],
                secondModel.ItemFactors[contentId]);
        }
    }

    [Fact]
    public void Train_EmptyDataset_ShouldThrow()
    {
        var dataset = new ImplicitInteractionDataset(
            Array.Empty<ImplicitUserItemPreference>());

        var trainer = CreateTrainer();

        Assert.Throws<ArgumentException>(
            () => trainer.Train(dataset));
    }
}