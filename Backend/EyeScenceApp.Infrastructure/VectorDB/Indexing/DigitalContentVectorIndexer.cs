
using EyeScenceApp.Application.Commen;
using EyeScenceApp.Application.DTOs.DigitalContent;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Shared;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Qdrant.Client;
using Qdrant.Client.Grpc;

namespace EyeScenceApp.Infrastructure.VectorDb.Indexing;

public sealed class DigitalContentVectorIndexer
{
    private readonly IDigitalContentEmbeddingDataReader _dataReader;
    private readonly DigitalContentEmbeddingTextBuilder _textBuilder;
    private readonly IEmbeddingService _embeddingService;
    private readonly QdrantClient _qdrantClient;
    private readonly QdrantOptions _options;
    private readonly ILogger<DigitalContentVectorIndexer> _logger;

    public DigitalContentVectorIndexer(
        IDigitalContentEmbeddingDataReader dataReader,
        DigitalContentEmbeddingTextBuilder textBuilder,
        IEmbeddingService embeddingService,
        QdrantClient qdrantClient,
        IOptions<QdrantOptions> options,
        ILogger<DigitalContentVectorIndexer> logger)
    {
        _dataReader = dataReader;
        _textBuilder = textBuilder;
        _embeddingService = embeddingService;
        _qdrantClient = qdrantClient;
        _options = options.Value;
        _logger = logger;
    }

    public  async Task<DigitalContentIndexBatchResult> IndexBatchAsync(Guid? lastProcessedId,int batchSize, CancellationToken cancellationToken = default)
    {
        if (batchSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(batchSize));

        var contents = await _dataReader.GetBatchAsync(
            lastProcessedId,
            batchSize,
            cancellationToken);

        if (contents.Count == 0)
        {
            _logger.LogInformation("No more digital content to index.");
            return new DigitalContentIndexBatchResult(0, null);
        }

        _logger.LogInformation( "Generating embeddings for {Count} digital contents.",contents.Count);

        var texts = contents
            .Select(_textBuilder.Build)
            .ToList();

        var embeddings = await _embeddingService.GenerateEmbeddingsAsync(
            texts,
            cancellationToken);

        if (embeddings.Count != contents.Count)
        {
            throw new InvalidOperationException(
                $"Embedding count mismatch. Expected {contents.Count}, received {embeddings.Count}.");
        }

        var points = new List<PointStruct>(contents.Count);

        for (var i = 0; i < contents.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var embedding = embeddings[i];

            if (embedding.Length != _options.VectorSize)
            {
                throw new InvalidOperationException(
                    $"Invalid vector size for content {contents[i].Id}. " +
                    $"Expected {_options.VectorSize}, received {embedding.Length}.");
            }

            points.Add(CreatePoint(contents[i], embedding));
        }

        await _qdrantClient.UpsertAsync(
            collectionName: _options.CollectionName,
            points: points,
            wait: true,
            cancellationToken: cancellationToken);

        _logger.LogInformation(
            "Successfully indexed {Count} digital contents into Qdrant collection {CollectionName}.",
            points.Count,
            _options.CollectionName);
        return new DigitalContentIndexBatchResult(
            points.Count,
            contents[^1].Id);
    }

    private static PointStruct CreatePoint(DigitalContentEmbeddingData content,float[] embedding)
    {
        return new PointStruct
        {
            Id = new PointId
            {
                Uuid = content.Id.ToString()
            },

            Vectors = embedding,

            Payload =
            {
                ["content_id"] = content.Id.ToString(),
                ["title"] = content.Title,
                ["content_type"] = content.ContentType,
                ["country"] = content.CountryOfOrigin,
                ["release_year"] = content.ReleaseYear,
                ["genres"] = content.Genres
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToArray()
            }
        };
    }
}
