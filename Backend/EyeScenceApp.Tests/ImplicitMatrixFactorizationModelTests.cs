using EyeScenceApp.Application.Features.Recommendations.ImplicitMatrixFactorization;

namespace EyeScenceApp.Tests.Recommendations;

public class ImplicitMatrixFactorizationModelTests
{
    [Fact]
    public void Constructor_InvalidFeatureCount_ShouldThrow()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new ImplicitMatrixFactorizationModel(0));
    }

    [Fact]
    public void SetUserFactor_InvalidDimension_ShouldThrow()
    {
        var model = new ImplicitMatrixFactorizationModel(3);

        Assert.Throws<ArgumentException>(() => model.SetUserFactor("user-1", [0.1, 0.2]));
    }

    [Fact]
    public void PredictPreference_ShouldReturnDotProduct()
    {
        var model = new ImplicitMatrixFactorizationModel(3);

        var userId = "user-1";
        var contentId = Guid.NewGuid();

        model.SetUserFactor(userId, [0.2, 0.4, 0.6]);
        model.SetItemFactor(contentId, [0.5, 0.5, 0.5]);

        var result = model.PredictPreference(userId, contentId);

        Assert.Equal(0.6, result, 10);
    }

    [Fact]
    public void PredictPreference_UnknownUser_ShouldThrow()
    {
        var model = new ImplicitMatrixFactorizationModel(2);

        Assert.Throws<KeyNotFoundException>(
            () => model.PredictPreference("unknown", Guid.NewGuid()));
    }
}