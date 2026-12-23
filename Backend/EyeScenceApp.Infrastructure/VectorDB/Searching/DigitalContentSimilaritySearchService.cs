using EyeScenceApp.Application.DTOs.DigitalContent;
using EyeScenceApp.Application.Features.SimilaritySearch.Interfaces;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Shared;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Qdrant.Client;
using Qdrant.Client.Grpc;

namespace EyeScenceApp.Infrastructure.VectorDB.Searching
{
    public sealed class DigitalContentSimilaritySearchService : IDigitalContentSimilaritySearchService
    {
        private const int MaxLimit = 50;

        private readonly IEmbeddingService _embeddingService;
        private readonly QdrantClient _qdrantClient;
        private readonly QdrantOptions _qdrantOptions;
        private readonly ILogger<DigitalContentSimilaritySearchService> _logger;

        public DigitalContentSimilaritySearchService(IEmbeddingService embeddingService, QdrantClient qdrantClient, IOptions<QdrantOptions> qdrantOptions, ILogger<DigitalContentSimilaritySearchService> logger)
        {
            _embeddingService = embeddingService ?? throw new ArgumentNullException(nameof(embeddingService));
            _qdrantClient = qdrantClient ?? throw new ArgumentNullException(nameof(qdrantClient));
            _qdrantOptions = qdrantOptions?.Value ?? throw new ArgumentNullException(nameof(qdrantOptions));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<IReadOnlyList<DigitalContentSimilarityMatch>> GetSimilarContentAsync(Guid digitalContentId, int limit = 10, CancellationToken cancellationToken = default)
        {
            if (digitalContentId == Guid.Empty)
                throw new ArgumentException("Digital content id cannot be empty.", nameof(digitalContentId));

            ValidateLimit(limit);

            var mainId = digitalContentId.ToString();

            var similarPoints = await _qdrantClient.RecommendAsync(
                collectionName: _qdrantOptions.CollectionName,
                positive: new[]
                {
                    new PointId { Uuid = mainId }
                },
                limit: (ulong)(limit + 1),
                cancellationToken: cancellationToken);

            // Exclude the source item, dedupe, preserve Qdrant ranking.
            var matches = similarPoints
                .Where(p => p.Id?.Uuid is { Length: > 0 } uuid &&
                            !string.Equals(uuid, mainId, StringComparison.OrdinalIgnoreCase))
                .Select(p => TryCreateMatch(p.Id!.Uuid, p.Score))
                .Where(m => m is not null)
                .Select(m => m!)
                .DistinctBy(m => m.DigitalContentId)
                .Take(limit)
                .ToList();

            _logger.LogInformation(
                "Similarity search completed. SourceId={SourceId}, Results={ResultCount}",
                digitalContentId, matches.Count);

            return matches;
        }

        public async Task<IReadOnlyList<DigitalContentSimilarityMatch>> SearchAsync(
            string query,
            int limit = 10,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(query))
                throw new ArgumentException("Search query cannot be empty.", nameof(query));

            ValidateLimit(limit);

            var queryEmbedding = await _embeddingService.GenerateEmbeddingAsync(query.Trim(), cancellationToken);

            if (queryEmbedding is null || queryEmbedding.Length == 0)
                throw new InvalidOperationException("Embedding service returned an empty vector.");

            if (queryEmbedding.Length != _qdrantOptions.VectorSize)
            {
                throw new InvalidOperationException(
                    $"Invalid query embedding dimensions. Expected {_qdrantOptions.VectorSize}, " +
                    $"but received {queryEmbedding.Length}.");
            }

            // Qdrant.Client requires a Query wrapper for the nearest-neighbor search.
            var searchResults = await _qdrantClient.QueryAsync(
                collectionName: _qdrantOptions.CollectionName,
                query: new Query { Nearest = queryEmbedding.ToArray() },
                limit: (ulong)limit,
                cancellationToken: cancellationToken);

            var matches = searchResults
                .Where(p => p.Id?.Uuid is { Length: > 0 })
                .Select(p => TryCreateMatch(p.Id!.Uuid, p.Score))
                .Where(m => m is not null)
                .Select(m => m!)
                .DistinctBy(m => m.DigitalContentId)
                .Take(limit)
                .ToList();

            _logger.LogInformation(
                "Semantic search completed. Query={Query}, Results={ResultCount}",
                query, matches.Count);

            return matches;
        }

        private static void ValidateLimit(int limit)
        {
            if (limit < 1 || limit > MaxLimit)
                throw new ArgumentOutOfRangeException(
                    nameof(limit), $"Search limit must be between 1 and {MaxLimit}.");
        }

        private static DigitalContentSimilarityMatch? TryCreateMatch(string uuid, float score)
        {
            return Guid.TryParse(uuid, out var id)
                ? new DigitalContentSimilarityMatch(DigitalContentId: id, Score: score)
                : null;
        }
    }
}