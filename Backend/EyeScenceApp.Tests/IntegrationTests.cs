using EyeScenceApp.Domain.Shared;
using EyeScenceApp.Infrastructure.VectorDb.Embeddings;
using Microsoft.Extensions.Options;
using Xunit;

namespace EyeScenceApp.Infrastructure.Tests;

public class IntegrationTests
{
    [Fact]
    public async Task SingleAndBatchInference_ShouldProduceEquivalentEmbeddings()
    {
        // Arrange
        var modelPath = Environment.GetEnvironmentVariable("E5_MODEL_PATH");
        var tokenizerPath = Environment.GetEnvironmentVariable("E5_TOKENIZER_PATH");

        Assert.False(string.IsNullOrWhiteSpace(modelPath));
        Assert.False(string.IsNullOrWhiteSpace(tokenizerPath));

        Assert.True(File.Exists(modelPath), $"Model not found: {modelPath}");
        Assert.True(File.Exists(tokenizerPath), $"Tokenizer not found: {tokenizerPath}");

        var settings = Options.Create(new EmbeddingModelOptions
        {
            ModelPath = modelPath!,
            TokenizerPath = tokenizerPath!,
            VectorSize = 768,
            MaxSequenceLength = 512,
            IntraOpNumThreads = 2,
            MaxConcurrentInferences = 1,
            MaxBatchSize = 8
        });

        using var tokenizer = new E5Tokenizer(settings);
        using var model = new OnnxEmbeddingModel(settings);

        var service = new E5EmbeddingService(tokenizer, model);

        const string text = "A science fiction film about space exploration.";

        // Act
        var single = await service.GenerateEmbeddingAsync(text);

        var batch = await service.GenerateEmbeddingsAsync(
            new[]
            {
                text,
                "A historical drama about ancient Egypt."
            });

        // Assert
        Assert.Equal(768, single.Length);
        Assert.Equal(2, batch.Count);
        Assert.Equal(768, batch[0].Length);
        Assert.Equal(768, batch[1].Length);

        for (var i = 0; i < 768; i++)
        {
            Assert.InRange(
                MathF.Abs(single[i] - batch[0][i]),
                0f,
                0.0001f);
        }

        // Check L2 normalization.
        var norm = MathF.Sqrt(single.Sum(x => x * x));

        Assert.InRange(norm, 0.999f, 1.001f);

        Assert.All(single, value => Assert.True(float.IsFinite(value)));
        Assert.All(batch[0], value => Assert.True(float.IsFinite(value)));
        Assert.All(batch[1], value => Assert.True(float.IsFinite(value)));
    }
}