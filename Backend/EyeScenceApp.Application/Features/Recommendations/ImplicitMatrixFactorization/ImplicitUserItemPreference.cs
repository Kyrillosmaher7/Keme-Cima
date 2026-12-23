
namespace EyeScenceApp.Application.Features.Recommendations.ImplicitMatrixFactorization;

public sealed record ImplicitUserItemPreference(
    string UserId,
    Guid DigitalContentId,
    double Preference,
    double Confidence);
