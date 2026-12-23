using EyeScenceApp.Domain.Shared;
using EyeScenceApp.Infrastructure.VectorDb.Embeddings;
using Microsoft.Extensions.Options;
using Xunit;

namespace EyeScenceApp.Infrastructure.Tests.VectorDb.Embeddings;

public class E5TokenizerTests
{
    private static E5Tokenizer CreateTokenizer()
    {
        var options = Options.Create(new EmbeddingModelOptions
        {
            TokenizerPath = Environment.GetEnvironmentVariable(
                "E5_TOKENIZER_PATH")!,

            MaxSequenceLength = 16
        });

        return new E5Tokenizer(options);
    }

    [Fact]
    public void EncodeQuery_ShouldAddBosAndEosTokens()
    {
        var tokenizer = CreateTokenizer();

        var tokens = tokenizer.EncodeQuery(
            "Find science fiction movies");

        Assert.Equal(0, tokens[0]);
        Assert.Equal(2, tokens[^1]);
    }

    [Fact]
    public void EncodePassage_ShouldRespectMaximumSequenceLength()
    {
        var tokenizer = CreateTokenizer();

        var longText = string.Join(
            " ",
            Enumerable.Repeat("science fiction movie", 100));

        var tokens = tokenizer.EncodePassage(longText);

        Assert.Equal(16, tokens.Length);
        Assert.Equal(0, tokens[0]);
        Assert.Equal(2, tokens[^1]);
    }

    [Fact]
    public void QueryAndPassage_ShouldUseDifferentPrefixes()
    {
        var tokenizer = CreateTokenizer();

        var queryTokens = tokenizer.EncodeQuery("Interstellar");
        var passageTokens = tokenizer.EncodePassage("Interstellar");

        Assert.False(queryTokens.SequenceEqual(passageTokens));
    }
}