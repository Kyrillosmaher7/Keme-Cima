using Microsoft.ML.Tokenizers;
using Microsoft.Extensions.Options;
using EyeScenceApp.Domain.Shared;

namespace EyeScenceApp.Infrastructure.VectorDb.Embeddings;

public sealed class E5Tokenizer : IDisposable
{
    private const int BosTokenId = 0;
    private const int PadTokenId = 1;
    private const int EosTokenId = 2;

    private readonly SentencePieceTokenizer _tokenizer;
    private readonly int _maxSequenceLength;

    public E5Tokenizer(IOptions<EmbeddingModelOptions> options)
    {
        var settings = options.Value;

        var tokenizerPath = options.Value.TokenizerPath;

        if (!File.Exists(tokenizerPath))
        {
            throw new FileNotFoundException(
                $"E5 SentencePiece tokenizer model was not found. " +
                $"Configured path: '{tokenizerPath}'. " +
                $"Current directory: '{Environment.CurrentDirectory}'. " +
                $"Application directory: '{AppContext.BaseDirectory}'.",
                tokenizerPath);
        }

        if (settings.MaxSequenceLength < 3 || settings.MaxSequenceLength > 512)
        {
            throw new InvalidOperationException("MaxSequenceLength must be between 3 and 512.");
        }

        _maxSequenceLength = settings.MaxSequenceLength;

        using var stream = File.OpenRead(settings.TokenizerPath);

        _tokenizer = SentencePieceTokenizer.Create(stream, addBeginningOfSentence: false,addEndOfSentence: false);
    }

    public int[] Encode(string text, string prefix)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);

        var input = $"{prefix}{NormalizeText(text)}";

        // Raw SentencePiece token IDs, without special tokens.
        var tokenIds = _tokenizer.EncodeToIds(input);

        // Reserve two positions for BOS and EOS.
        var contentLength = Math.Min(tokenIds.Count, _maxSequenceLength - 2);

        var result = new int[contentLength + 2];

        result[0] = BosTokenId;

        for (var i = 0; i < contentLength; i++)
        {
            result[i + 1] = tokenIds[i];
        }

        result[^1] = EosTokenId;

        return result;
    }

    public int[] EncodeQuery(string text)
        => Encode(text, "query: ");

    public int[] EncodePassage(string text)
        => Encode(text, "passage: ");

    public int PadToken => PadTokenId;

    private static string NormalizeText(string text)
    {
        // Keep this conservative. Do not lowercase, remove Arabic
        // diacritics, or strip punctuation: preserve the model's input.
        return text.Trim();
    }

    public void Dispose()
    {
        // SentencePieceTokenizer does not need to be disposed.
    }
}