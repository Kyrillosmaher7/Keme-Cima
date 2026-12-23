using EyeScenceApp.Application.Features.Recommendations.ExplicitMatrixFactorization;
using EyeScenceApp.Application.Features.Recommendations.ImplicitMatrixFactorization;

namespace EyeScenceApp.Application.Features.Recommendations.Hybrid;

/// <summary>A content item that can be recommended.</summary>
public sealed record CatalogItem(Guid Id, double AverageRating, int RatingsCount);

/// <summary>Immutable result of one training run. A part is null when it had no data.</summary>
public sealed record RecommendationModel(
    ImplicitMatrixFactorizationModel? Implicit,
    double[,]? ImplicitItemGram,
    MatrixFactorizationModel? Explicit,
    IReadOnlyDictionary<Guid, int> ItemAudience,
    DateTime TrainedAtUtc);
