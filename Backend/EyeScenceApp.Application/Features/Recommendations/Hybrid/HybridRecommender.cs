using EyeScenceApp.Application.Features.Recommendations.ExplicitMatrixFactorization;
using EyeScenceApp.Application.Features.Recommendations.ImplicitMatrixFactorization;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.Enums;

namespace EyeScenceApp.Application.Features.Recommendations.Hybrid;

/// <summary>
/// Combines implicit feedback (ALS), explicit ratings (SGD) and popularity
/// into one ranking.
/// </summary>
public sealed class HybridRecommender
{
    private const double PopularityPrior = 5.0;

    private readonly RecommendationOptions _options;
    private readonly ConfidenceCalculator _confidence;
    private readonly GradientDescentTrainer _explicitTrainer = new(new CostFunction());
    private readonly GramMatrixCalculator _gram = new();
    private readonly LinearSystemSolver _solver = new();
    private readonly UserFactorUpdater _userUpdater;

    public HybridRecommender(RecommendationOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
        _confidence = new ConfidenceCalculator(options.Implicit);
        _userUpdater = new UserFactorUpdater(_solver);
    }

    public RecommendationModel Train(IReadOnlyCollection<UserContentInteraction> interactions)
    {
        ArgumentNullException.ThrowIfNull(interactions);

        ImplicitMatrixFactorizationModel? implicitModel = null;
        double[,]? itemGram = null;
        var positives = _confidence.Calculate(PositiveSignals(interactions));

        if (positives.Preferences.Count > 0)
        {
            implicitModel = CreateImplicitTrainer(positives.DigitalContentIds.Count).Train(positives);
            itemGram = _gram.Calculate(implicitModel.ItemFactors.Values, implicitModel.NumberOfFeatures);
        }

        var ratings = Ratings(interactions);
        var explicitModel = ratings.Count > 0
            ? _explicitTrainer.Train(ratings, _options.Explicit)
            : null;

        var audience = positives.Preferences
            .GroupBy(x => x.DigitalContentId)
            .ToDictionary(x => x.Key, x => x.Count());

        return new RecommendationModel(implicitModel, itemGram, explicitModel, audience, DateTime.UtcNow);
    }

    /// <summary>
    /// Ranks the catalog for one user. <paramref name="userInteractions"/> is read at
    /// request time, so users who appeared or changed after training are still served.
    /// </summary>
    public IReadOnlyList<Guid> Rank(
        RecommendationModel model,
        IReadOnlyCollection<UserContentInteraction> userInteractions,
        IReadOnlyCollection<CatalogItem> catalog)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(userInteractions);
        ArgumentNullException.ThrowIfNull(catalog);

        // A click is only mild interest; anything stronger means the user knows the title.
        var seen = userInteractions
            .Where(x => x.InteractionType != InteractionType.Click)
            .Select(x => x.DigitalContentId)
            .ToHashSet();

        var candidates = catalog.Where(x => !seen.Contains(x.Id)).ToList();
        if (candidates.Count == 0)
            return Array.Empty<Guid>();

        var userFactors = ImplicitUserFactors(model, userInteractions);
        var ratings = Ratings(userInteractions);
        var explicitProfile = ExplicitProfile(model.Explicit, ratings);

        double implicitWeight = userFactors is null ? 0 : _options.ImplicitWeight;
        double explicitWeight = explicitProfile is null
            ? 0
            : _options.ExplicitWeight * Math.Min(1.0,
                ratings.Count / (double)Math.Max(1, _options.RatingsForFullExplicitWeight));
        double popularityWeight = _options.PopularityWeight;

        // Absolute 0..1 scales, not min-max: stretching would turn tiny, meaningless
        // differences between predictions into the largest possible gap.
        var implicitScores = candidates.Select(c =>
            userFactors is not null && model.Implicit!.ItemFactors.TryGetValue(c.Id, out var item)
                ? Math.Clamp(Dot(userFactors, item), 0.0, 1.0) // ALS target preference is 1
                : 0.0).ToArray();

        var explicitScores = candidates.Select(c => explicitProfile is null
            ? 0.0
            : Math.Clamp(Predict(model.Explicit!, explicitProfile, c.Id) / 5.0, 0.0, 1.0)).ToArray();

        var popularity = Popularity(model, candidates);

        double total = implicitWeight + explicitWeight + popularityWeight;

        return candidates
            .Select((c, i) => new
            {
                c.Id,
                Score = total <= 0 ? 0 :
                    (implicitWeight * implicitScores[i]
                     + explicitWeight * explicitScores[i]
                     + popularityWeight * popularity[i]) / total,
                Popularity = popularity[i]
            })
            .OrderByDescending(x => x.Score)
            .ThenByDescending(x => x.Popularity)
            .ThenBy(x => x.Id) // stable order, so pages never overlap
            .Select(x => x.Id)
            .ToList();
    }

    /// <summary>
    /// With nearly as many features as titles the model memorises each title and
    /// cannot relate them, so small catalogs get fewer features.
    /// </summary>
    private ImplicitMatrixFactorizationTrainer CreateImplicitTrainer(int itemCount)
    {
        var configured = _options.Implicit;
        var options = new ImplicitFeedbackOptions
        {
            NumberOfFeatures = Math.Min(configured.NumberOfFeatures, Math.Max(2, itemCount / 5)),
            NumberOfIterations = configured.NumberOfIterations,
            Regularization = configured.Regularization,
            RandomSeed = configured.RandomSeed
        };

        return new ImplicitMatrixFactorizationTrainer(
            options,
            new FactorInitializer(),
            _gram,
            _userUpdater,
            new ItemFactorUpdater(_solver));
    }

    /// <summary>Drops every signal for titles the user rated as disliked.</summary>
    private IEnumerable<UserContentInteraction> PositiveSignals(IEnumerable<UserContentInteraction> interactions)
    {
        var all = interactions.ToList();
        var disliked = all
            .Where(x => x.InteractionType == InteractionType.Rating
                        && x.RatingValue < _options.PositiveRatingThreshold)
            .Select(x => (x.UserId, x.DigitalContentId))
            .ToHashSet();

        return all.Where(x => !disliked.Contains((x.UserId, x.DigitalContentId)));
    }

    private static List<RatingInteraction> Ratings(IEnumerable<UserContentInteraction> interactions) =>
        interactions
            .Where(x => x.InteractionType == InteractionType.Rating && x.RatingValue.HasValue)
            .GroupBy(x => (x.UserId, x.DigitalContentId))
            .Select(g => new RatingInteraction(
                g.Key.UserId,
                g.Key.DigitalContentId,
                g.OrderByDescending(x => x.OccurredAt).First().RatingValue!.Value))
            .ToList();

    private double[]? ImplicitUserFactors(RecommendationModel model, IReadOnlyCollection<UserContentInteraction> interactions)
    {
        if (model.Implicit is null)
            return null;

        var known = _confidence.Calculate(PositiveSignals(interactions)).Preferences
            .Where(x => model.Implicit.ItemFactors.ContainsKey(x.DigitalContentId))
            .ToList();

        return known.Count == 0
            ? null
            : _userUpdater.Solve(model.Implicit, known, model.ImplicitItemGram!, _options.Implicit.Regularization);
    }

    /// <summary>
    /// Fits the user's bias (index 0) and factors to their current ratings while the
    /// item side stays fixed (ridge regression).
    /// </summary>
    private double[]? ExplicitProfile(MatrixFactorizationModel? model, List<RatingInteraction> ratings)
    {
        if (model is null)
            return null;

        var known = ratings.Where(x => model.ItemFactors.ContainsKey(x.DigitalContentId)).ToList();
        if (known.Count == 0)
            return null;

        int size = model.NumberOfFeatures + 1;
        var matrix = new double[size, size];
        var vector = new double[size];
        var features = new double[size];

        foreach (var rating in known)
        {
            features[0] = 1.0;
            model.ItemFactors[rating.DigitalContentId].CopyTo(features, 1);
            double target = rating.Rating - model.GlobalMean - model.ItemBiases[rating.DigitalContentId];

            for (int row = 0; row < size; row++)
            {
                vector[row] += features[row] * target;
                for (int column = 0; column < size; column++)
                    matrix[row, column] += features[row] * features[column];
            }
        }

        double ridge = Math.Max(1.0, _options.Explicit.Regularization * known.Count);
        for (int i = 0; i < size; i++)
            matrix[i, i] += ridge;

        return _solver.Solve(matrix, vector);
    }

    private static double Predict(MatrixFactorizationModel model, double[] profile, Guid id)
    {
        double prediction = model.GlobalMean + profile[0];
        if (!model.ItemFactors.TryGetValue(id, out var item))
            return prediction; // unrated title: neutral estimate

        prediction += model.ItemBiases[id];
        for (int k = 0; k < model.NumberOfFeatures; k++)
            prediction += profile[k + 1] * item[k];

        return prediction;
    }

    /// <summary>Half Bayesian-average rating, half audience size; both in 0..1.</summary>
    private static double[] Popularity(RecommendationModel model, List<CatalogItem> candidates)
    {
        var rated = candidates.Where(x => x.RatingsCount > 0).ToList();
        double mean = rated.Count == 0
            ? 0
            : rated.Sum(x => x.AverageRating * x.RatingsCount) / rated.Sum(x => x.RatingsCount);
        double maxAudience = model.ItemAudience.Count == 0 ? 0 : model.ItemAudience.Values.Max();

        return candidates.Select(c =>
        {
            double quality = (c.AverageRating * c.RatingsCount + mean * PopularityPrior)
                             / (c.RatingsCount + PopularityPrior) / 5.0;
            double audience = maxAudience == 0
                ? 0
                : Math.Log(1 + model.ItemAudience.GetValueOrDefault(c.Id)) / Math.Log(1 + maxAudience);
            return (quality + audience) / 2.0;
        }).ToArray();
    }

    private static double Dot(double[] left, double[] right)
    {
        double sum = 0;
        for (int i = 0; i < left.Length; i++)
            sum += left[i] * right[i];
        return sum;
    }
}
