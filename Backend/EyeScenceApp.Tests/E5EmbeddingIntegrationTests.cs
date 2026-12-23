using EyeScenceApp.Domain.Shared;
using EyeScenceApp.Infrastructure.VectorDb.Embeddings;
using Microsoft.Extensions.Options;
using Xunit;

namespace EyeScenceApp.Infrastructure.Tests.VectorDb.Embeddings;

public class E5EmbeddingIntegrationTests
{
    [Fact]
    public async Task GenerateEmbeddings_ShouldReturnNormalized768DimensionalVectors()
    {
        var modelPath = Environment.GetEnvironmentVariable(
            "E5_MODEL_PATH");

        var tokenizerPath = Environment.GetEnvironmentVariable(
            "E5_TOKENIZER_PATH");

        if (string.IsNullOrWhiteSpace(modelPath) ||
            string.IsNullOrWhiteSpace(tokenizerPath) ||
            !File.Exists(modelPath) ||
            !File.Exists(tokenizerPath))
        {
            // Integration test requires the downloaded model assets.
            return;
        }

        var settings = Options.Create(new EmbeddingModelOptions
        {
            ModelPath = modelPath,
            TokenizerPath = tokenizerPath,
            VectorSize = 768,
            MaxSequenceLength = 512,
            IntraOpNumThreads = 2,
            MaxConcurrentInferences = 1,
            MaxBatchSize = 2
        });

        using var tokenizer = new E5Tokenizer(settings);
        using var model = new OnnxEmbeddingModel(settings);

        var service = new E5EmbeddingService(tokenizer, model);

        var texts = new[]
        {
            "A science fiction film about space exploration.",
            "فيلم خيال علمي عن استكشاف الفضاء."
        };

        var embeddings = await service.GenerateEmbeddingsAsync(texts);

        Assert.Equal(2, embeddings.Count);

        foreach (var embedding in embeddings)
        {
            Assert.Equal(768, embedding.Length);

            Assert.All(
                embedding,
                value => Assert.True(float.IsFinite(value)));

            var norm = MathF.Sqrt(
                embedding.Sum(value => value * value));

            Assert.InRange(norm, 0.999f, 1.001f);
        }
    }
}