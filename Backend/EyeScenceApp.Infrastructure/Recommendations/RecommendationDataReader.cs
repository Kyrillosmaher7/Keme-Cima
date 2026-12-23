using EyeScenceApp.Application.Commen;
using EyeScenceApp.Application.Features.Recommendations.Hybrid;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.Enums;
using EyeScenceApp.Infrastructure.DbContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EyeScenceApp.Infrastructure.Recommendations
{
    /// <summary>
    /// Builds the interaction stream from the tables that already hold user activity,
    /// so existing data counts from day one and removals take effect automatically.
    /// </summary>
    public sealed class RecommendationDataReader : IRecommendationDataReader
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<RecommendationDataReader> _logger;

        public RecommendationDataReader(ApplicationDbContext context, ILogger<RecommendationDataReader> logger)
        {
            _context = context;
            _logger = logger;
        }

        public Task<IReadOnlyList<UserContentInteraction>> GetAllInteractionsAsync(CancellationToken cancellationToken = default) =>
            ReadAsync(null, cancellationToken);

        public Task<IReadOnlyList<UserContentInteraction>> GetUserInteractionsAsync(string userId, CancellationToken cancellationToken = default) =>
            ReadAsync(userId, cancellationToken);

        public async Task<IReadOnlyList<CatalogItem>> GetCatalogAsync(CancellationToken cancellationToken = default) =>
            await _context.DigitalContents
                .AsNoTracking()
                .Select(x => new CatalogItem(x.Id, x.Rate, x.RatesCount))
                .ToListAsync(cancellationToken);

        private async Task<IReadOnlyList<UserContentInteraction>> ReadAsync(string? userId, CancellationToken cancellationToken)
        {
            var result = new List<UserContentInteraction>();

            var ratings = await _context.Rates.AsNoTracking()
                .Where(x => userId == null || x.UserId == userId)
                .Select(x => new { x.UserId, x.DigitalContentId, x.Value, x.Date })
                .ToListAsync(cancellationToken);

            // Only the latest rating counts if a user rated the same title twice.
            result.AddRange(ratings
                .GroupBy(x => (x.UserId, x.DigitalContentId))
                .Select(g => g.OrderByDescending(x => x.Date).First())
                .Select(x => new UserContentInteraction
                {
                    UserId = x.UserId,
                    DigitalContentId = x.DigitalContentId,
                    InteractionType = InteractionType.Rating,
                    RatingValue = (float)x.Value,
                    // Strength must be positive; a zero rating is filtered as a dislike later.
                    Strength = Math.Max(0.1, x.Value) / 5.0,
                    OccurredAt = x.Date
                }));

            var favorites = await _context.Favorites.AsNoTracking()
                .Where(x => userId == null || x.UserId == userId)
                .Select(x => new { x.UserId, x.DigitalContentId })
                .ToListAsync(cancellationToken);
            result.AddRange(favorites.Select(x => Signal(x.UserId, x.DigitalContentId, InteractionType.Favorite)));

            var watchList = await _context.WatchLists.AsNoTracking()
                .Where(x => userId == null || x.UserId == userId)
                .Select(x => new { x.UserId, x.DigitalContentId })
                .ToListAsync(cancellationToken);
            result.AddRange(watchList.Select(x => Signal(x.UserId, x.DigitalContentId, InteractionType.Watchlist)));

            var watched = await _context.WatchedByUser.AsNoTracking()
                .Where(x => userId == null || x.UserId == userId)
                .Select(x => new { x.UserId, x.DigitalContentId })
                .ToListAsync(cancellationToken);
            result.AddRange(watched.Select(x => Signal(x.UserId, x.DigitalContentId, InteractionType.Watched)));

            try
            {
                result.AddRange(await _context.UserContentInteractions.AsNoTracking()
                    .Where(x => x.InteractionType == InteractionType.Click
                                && (userId == null || x.UserId == userId))
                    .ToListAsync(cancellationToken));
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                // Typically the migration has not been applied yet; the other signals still work.
                _logger.LogWarning(exception, "Click data is unavailable; recommending without it.");
            }

            return result;
        }

        private static UserContentInteraction Signal(string userId, Guid contentId, InteractionType type) => new()
        {
            UserId = userId,
            DigitalContentId = contentId,
            InteractionType = type,
            Strength = 1.0
        };
    }
}
