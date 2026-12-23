using EyeScenceApp.Application.Commen;
using EyeScenceApp.Application.Features.Recommendations.ExplicitMatrixFactorization;
using EyeScenceApp.Application.Features.Recommendations.Hybrid;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.Enums;
using EyeScenceApp.Domain.RepositoriesInterfaces;

namespace EyeScenceApp.Tests.Recommendations;

public class HybridRecommenderTests
{
    // Two tastes: items 0-9 ("A") and items 10-19 ("B").
    private static readonly Guid[] Items = Enumerable.Range(1, 20)
        .Select(i => new Guid(i, 0, 0, new byte[8])).ToArray();

    private static readonly CatalogItem[] Catalog = Items.Select(id => new CatalogItem(id, 0, 0)).ToArray();

    private static UserContentInteraction Signal(string user, Guid item, InteractionType type, float? rating = null) => new()
    {
        UserId = user,
        DigitalContentId = item,
        InteractionType = type,
        RatingValue = rating,
        Strength = 1.0,
        OccurredAt = DateTime.UtcNow
    };

    private static List<UserContentInteraction> Community()
    {
        var random = new Random(7);
        var result = new List<UserContentInteraction>();

        for (int u = 0; u < 40; u++)
        {
            int group = u % 2;
            foreach (var index in Enumerable.Range(group * 10, 10).OrderBy(_ => random.Next()).Take(6))
            {
                result.Add(Signal($"u{u}", Items[index], InteractionType.Watched));
                result.Add(Signal($"u{u}", Items[index], InteractionType.Rating, 4.5f));
            }
        }

        return result;
    }

    private static HybridRecommender Recommender() => new(new RecommendationOptions());

    private static bool IsGroupA(Guid id) => Array.IndexOf(Items, id) < 10;

    [Fact]
    public void Rank_NewUserAfterTraining_GetsTheirTaste()
    {
        var recommender = Recommender();
        var model = recommender.Train(Community());

        // Not part of training: factors must be folded in at request time.
        var history = new[]
        {
            Signal("new", Items[0], InteractionType.Favorite),
            Signal("new", Items[1], InteractionType.Watched),
            Signal("new", Items[2], InteractionType.Rating, 5f)
        };

        var ranked = recommender.Rank(model, history, Catalog);

        Assert.Equal(17, ranked.Count);
        Assert.All(ranked.Take(7), id => Assert.True(IsGroupA(id)));
    }

    [Fact]
    public void Rank_ExcludesKnownTitles_ButNotClickedOnes()
    {
        var recommender = Recommender();
        var model = recommender.Train(Community());
        var history = new[]
        {
            Signal("new", Items[0], InteractionType.Watched),
            Signal("new", Items[1], InteractionType.Watchlist),
            Signal("new", Items[2], InteractionType.Favorite),
            Signal("new", Items[3], InteractionType.Rating, 1f),
            Signal("new", Items[4], InteractionType.Click)
        };

        var ranked = recommender.Rank(model, history, Catalog);

        foreach (var item in Items.Take(4))
            Assert.DoesNotContain(item, ranked);
        Assert.Contains(Items[4], ranked);
    }

    [Fact]
    public void Rank_LowRating_IsNotTreatedAsInterest()
    {
        var recommender = Recommender();
        var model = recommender.Train(Community());

        // Watched and hated two "A" titles, liked two "B" titles.
        var history = new[]
        {
            Signal("new", Items[0], InteractionType.Watched),
            Signal("new", Items[0], InteractionType.Rating, 1f),
            Signal("new", Items[1], InteractionType.Watched),
            Signal("new", Items[1], InteractionType.Rating, 1f),
            Signal("new", Items[10], InteractionType.Favorite),
            Signal("new", Items[11], InteractionType.Favorite)
        };

        var ranked = recommender.Rank(model, history, Catalog);

        Assert.All(ranked.Take(5), id => Assert.False(IsGroupA(id)));
    }

    [Fact]
    public void Rank_ColdStartUser_GetsMostPopularFirst()
    {
        var recommender = Recommender();
        var model = recommender.Train(Array.Empty<UserContentInteraction>());
        var catalog = new[]
        {
            new CatalogItem(Items[0], 2.0, 50),
            new CatalogItem(Items[1], 4.8, 50),
            new CatalogItem(Items[2], 5.0, 1)
        };

        var ranked = recommender.Rank(model, Array.Empty<UserContentInteraction>(), catalog);

        Assert.Equal(new[] { Items[1], Items[2], Items[0] }, ranked);
    }

    [Fact]
    public void Train_OnlyImplicitOrZeroRatings_DoesNotThrow()
    {
        var recommender = Recommender();

        var implicitOnly = recommender.Train(new[] { Signal("a", Items[0], InteractionType.Click) });
        var zeroRating = recommender.Train(new[] { Signal("a", Items[0], InteractionType.Rating, 0f) });

        Assert.True(implicitOnly.Explicit is null);
        Assert.True(zeroRating.Implicit is null);
        Assert.False(zeroRating.Explicit is null);
    }

    [Fact]
    public void ExplicitTrainer_BeatsGuessingTheMean_OnHeldOutRatings()
    {
        var random = new Random(1);
        var items = Enumerable.Range(1, 60).Select(i => new Guid(i, 1, 0, new byte[8])).ToArray();
        var train = new List<RatingInteraction>();
        var test = new List<RatingInteraction>();

        for (int u = 0; u < 200; u++)
        {
            var picked = Enumerable.Range(0, 60).OrderBy(_ => random.Next()).Take(25).ToList();
            for (int n = 0; n < picked.Count; n++)
            {
                double value = (u % 2 == picked[n] % 2 ? 4.5 : 1.8) + random.NextDouble() * 0.8 - 0.4;
                (n < 20 ? train : test).Add(new($"u{u}", items[picked[n]], Math.Clamp(value, 1, 5)));
            }
        }

        var model = new GradientDescentTrainer(new CostFunction())
            .Train(train, new MatrixFactorizationTrainingOptions());
        var predictor = new MatrixFactorizationPredictor();
        double mean = train.Average(x => x.Rating);

        double modelError = Math.Sqrt(test.Average(t =>
            Math.Pow(predictor.Predict(model, t.UserId, t.DigitalContentId) - t.Rating, 2)));
        double meanError = Math.Sqrt(test.Average(t => Math.Pow(mean - t.Rating, 2)));

        Assert.True(modelError < meanError / 2, $"model {modelError:F3}, mean {meanError:F3}");
    }

    [Fact]
    public async Task Service_TrainsOnce_AndTracksClicks()
    {
        var fake = new Fake(Community());
        var service = new RecommendationService(fake, fake, Recommender(), new RecommendationModelStore());

        await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => service.GetRecommendedIdsAsync("u0")));
        Assert.Equal(1, fake.TrainingReads);

        await service.RetrainAsync();
        Assert.Equal(2, fake.TrainingReads);

        Assert.True(await service.TrackClickAsync("u0", Items[0]));
        Assert.False(await service.TrackClickAsync("u0", Guid.NewGuid()));
    }

    private sealed class Fake(List<UserContentInteraction> data) : IRecommendationDataReader, IUserContentInteractionRepository
    {
        public int TrainingReads;

        public Task<IReadOnlyList<UserContentInteraction>> GetAllInteractionsAsync(CancellationToken cancellationToken = default)
        {
            Interlocked.Increment(ref TrainingReads);
            return Task.FromResult<IReadOnlyList<UserContentInteraction>>(data);
        }

        public Task<IReadOnlyList<UserContentInteraction>> GetUserInteractionsAsync(string userId, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<UserContentInteraction>>(data.Where(x => x.UserId == userId).ToList());

        public Task<IReadOnlyList<CatalogItem>> GetCatalogAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<CatalogItem>>(Catalog);

        public Task<bool> RecordClickAsync(string userId, Guid digitalContentId, CancellationToken cancellationToken = default) =>
            Task.FromResult(Items.Contains(digitalContentId));
    }
}
