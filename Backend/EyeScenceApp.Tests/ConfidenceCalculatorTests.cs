
using EyeScenceApp.Application.Features.Recommendations.ImplicitMatrixFactorization;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.Enums;
using Xunit;

namespace EyeScenceApp.Tests.Recommendations;

public class ConfidenceCalculatorTests
{
    [Fact]
    public void Calculate_ShouldAggregateInteractions()
    {
        var contentId = Guid.NewGuid();

        var options = new ImplicitFeedbackOptions
        {
            Alpha = 0.5
        };

        var calculator = new ConfidenceCalculator(options);

        var interactions = new List<UserContentInteraction>
        {
            new UserContentInteraction
            {
                UserId = "user-1",
                DigitalContentId = contentId,
                InteractionType = InteractionType.Click,
                Strength = 1.0,
                OccurredAt = DateTime.UtcNow
            },
            new UserContentInteraction
            {
                UserId = "user-1",
                DigitalContentId = contentId,
                InteractionType = InteractionType.Watched,
                Strength = 1.0,
                OccurredAt = DateTime.UtcNow
            },
            new UserContentInteraction
            {
                UserId = "user-1",
                DigitalContentId = contentId,
                InteractionType = InteractionType.Favorite,
                Strength = 1.0,
                OccurredAt = DateTime.UtcNow
            }
        };

        var dataset = calculator.Calculate(interactions);

        var preference = Assert.Single(dataset.Preferences);

        Assert.Equal("user-1", preference.UserId);
        Assert.Equal(contentId, preference.DigitalContentId);
        Assert.Equal(1.0, preference.Preference);
        Assert.Equal(5.0, preference.Confidence);
    }

    [Fact]
    public void Calculate_DifferentUsers_ShouldProduceDifferentPreferences()
    {
        var contentId = Guid.NewGuid();

        var calculator = new ConfidenceCalculator(
            new ImplicitFeedbackOptions { Alpha = 0.5 });

        var interactions = new List<UserContentInteraction>
        {
            new UserContentInteraction
            {
                UserId = "user-1",
                DigitalContentId = contentId,
                InteractionType = InteractionType.Click,
                Strength = 1.0,
                OccurredAt = DateTime.UtcNow
            },
            new UserContentInteraction
            {
                UserId = "user-2",
                DigitalContentId = contentId,
                InteractionType = InteractionType.Favorite,
                Strength = 1.0,
                OccurredAt = DateTime.UtcNow
            }
        };

        var dataset = calculator.Calculate(interactions);

        Assert.Equal(2, dataset.Preferences.Count);

        Assert.Contains(dataset.Preferences, x => x.UserId == "user-1" && x.Confidence == 1.5);

        Assert.Contains(dataset.Preferences, x => x.UserId == "user-2" && x.Confidence == 3.0);
    }

    [Fact]
    public void Calculate_EmptyInteractions_ShouldReturnEmptyDataset()
    {
        var calculator = new ConfidenceCalculator(new ImplicitFeedbackOptions());

        var dataset = calculator.Calculate(Array.Empty<UserContentInteraction>());

        Assert.Empty(dataset.Preferences);
        Assert.Empty(dataset.UserIds);
        Assert.Empty(dataset.DigitalContentIds);
    }

    [Fact]
    public void Calculate_InvalidStrength_ShouldThrow()
    {
        var calculator = new ConfidenceCalculator(new ImplicitFeedbackOptions());

        var interactions = new List<UserContentInteraction>
        {
            new UserContentInteraction
            {
                UserId = "user-1",
                DigitalContentId = Guid.NewGuid(),
                InteractionType = InteractionType.Click,
                Strength = -1.0,
                OccurredAt = DateTime.UtcNow
            }
        };

        Assert.Throws<ArgumentException>(
            () => calculator.Calculate(interactions));
    }
}
