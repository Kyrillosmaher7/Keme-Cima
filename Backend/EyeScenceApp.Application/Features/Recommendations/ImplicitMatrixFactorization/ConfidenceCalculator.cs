
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.Enums;

namespace EyeScenceApp.Application.Features.Recommendations.ImplicitMatrixFactorization;

public sealed class ConfidenceCalculator
{
    private readonly ImplicitFeedbackOptions _options;

    public ConfidenceCalculator(ImplicitFeedbackOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));

        if (_options.Alpha < 0)
            throw new ArgumentOutOfRangeException(nameof(options.Alpha));
        ValidateOptions();
    }

    public ImplicitInteractionDataset Calculate(IEnumerable<UserContentInteraction> interactions)
    {
        ArgumentNullException.ThrowIfNull(interactions);

        var groupedInteractions = interactions
            .GroupBy(x => new
            {
                x.UserId,
                x.DigitalContentId
            });

        var preferences = new List<ImplicitUserItemPreference>();

        foreach (var group in groupedInteractions)
        {
            var totalStrength = 0.0;

            foreach (var interaction in group)
            {
                ValidateInteraction(interaction);

                var weight = GetInteractionWeight(interaction.InteractionType);

                totalStrength += interaction.Strength * weight;
            }

            var confidence = 1.0 + _options.Alpha * totalStrength;

            preferences.Add(
                new ImplicitUserItemPreference(
                    group.Key.UserId,
                    group.Key.DigitalContentId,
                    Preference: 1.0,
                    Confidence: confidence));
        }

        return new ImplicitInteractionDataset(preferences);
    }
    private void ValidateOptions()
    {
        if (!double.IsFinite(_options.Alpha) || _options.Alpha < 0)
            throw new ArgumentOutOfRangeException(nameof(_options.Alpha));

        var weights = new[]
        {
        _options.ClickWeight,
        _options.WatchlistWeight,
        _options.WatchedWeight,
        _options.FavoriteWeight,
        _options.RatingWeight
    };

        if (weights.Any(weight => !double.IsFinite(weight) || weight <= 0))
        {
            throw new ArgumentException(
                "All interaction weights must be positive finite numbers.",
                nameof(_options));
        }
    }
    private static void ValidateInteraction(UserContentInteraction interaction)
    {
        if (string.IsNullOrWhiteSpace(interaction.UserId))
            throw new ArgumentException("User ID cannot be empty.");

        if (interaction.DigitalContentId == Guid.Empty)
            throw new ArgumentException("Content ID cannot be empty.");

        if (!double.IsFinite(interaction.Strength) ||
            interaction.Strength <= 0)
        {
            throw new ArgumentException(
                "Interaction strength must be a positive finite number.");
        }
    }
    private double GetInteractionWeight(InteractionType interactionType)
    {
        return interactionType switch
        {
            InteractionType.Click => _options.ClickWeight,
            InteractionType.Watchlist => _options.WatchlistWeight,
            InteractionType.Watched => _options.WatchedWeight,
            InteractionType.Favorite => _options.FavoriteWeight,
            InteractionType.Rating => _options.RatingWeight,

            _ => throw new ArgumentOutOfRangeException(
                nameof(interactionType),
                interactionType,
                "Unsupported interaction type.")
        };
    }
}
