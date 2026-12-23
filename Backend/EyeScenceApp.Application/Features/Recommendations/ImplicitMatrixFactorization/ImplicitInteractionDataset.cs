
namespace EyeScenceApp.Application.Features.Recommendations.ImplicitMatrixFactorization;

public sealed class ImplicitInteractionDataset
{
    public IReadOnlyList<ImplicitUserItemPreference> Preferences { get; }

    public IReadOnlyCollection<string> UserIds { get; }

    public IReadOnlyCollection<Guid> DigitalContentIds { get; }

    public ImplicitInteractionDataset(
        IReadOnlyList<ImplicitUserItemPreference> preferences)
    {
        ArgumentNullException.ThrowIfNull(preferences);

        Preferences = preferences;

        UserIds = preferences
            .Select(x => x.UserId)
            .Distinct()
            .ToArray();

        DigitalContentIds = preferences
            .Select(x => x.DigitalContentId)
            .Distinct()
            .ToArray();
    }
}
