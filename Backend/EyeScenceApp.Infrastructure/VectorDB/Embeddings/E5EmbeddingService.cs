
using EyeScenceApp.Application.IServices;

namespace EyeScenceApp.Infrastructure.VectorDb.Embeddings;

public sealed class E5EmbeddingService : IEmbeddingService , IQueryEmbeddingService
{
    private readonly E5Tokenizer _tokenizer;
    private readonly OnnxEmbeddingModel _model;

    public E5EmbeddingService( E5Tokenizer tokenizer,OnnxEmbeddingModel model)
    {
        _tokenizer = tokenizer;
        _model = model;
    }

    public async Task<float[]> GenerateEmbeddingAsync( string text, CancellationToken cancellationToken = default)
    {
        var result = await GenerateEmbeddingsAsync( new[] { text },cancellationToken);
        return result[0];
    }

    public async Task<IReadOnlyList<float[]>> GenerateEmbeddingsAsync(IReadOnlyList<string> texts, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(texts);

        if (texts.Count == 0)
            return Array.Empty<float[]>();

        if (texts.Any(string.IsNullOrWhiteSpace))
        {
            throw new ArgumentException(
                "The input collection cannot contain null or empty texts.",
                nameof(texts));
        }

        // Content being stored in Qdrant uses passage:.
        var tokenized = texts
                            .Select(_tokenizer.EncodePassage)
                            .ToArray();

        return await _model.GenerateAsync( tokenized,cancellationToken);
    }

    // Search queries must use query:, not passage:.
    public async Task<float[]> GenerateQueryEmbeddingAsync(string query,CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(query);

        var tokens = _tokenizer.EncodeQuery(query);

        var result = await _model.GenerateAsync(
            new[] { tokens },
            cancellationToken);

        return result[0];
    }
}