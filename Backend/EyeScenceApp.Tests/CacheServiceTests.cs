

using EyeScenceApp.Application.IServices;
using EyeScenceApp.Infrastructure.Caching;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace EyeScenceApp.IntegrationTests.Caching;

public class CacheServiceTests
{
    private static ServiceProvider CreateServiceProvider()
    {
        var redisConnectionString =Environment.GetEnvironmentVariable("REDIS_CONNECTION_STRING");

        if (string.IsNullOrWhiteSpace(redisConnectionString))
        {
            throw new InvalidOperationException( "Set REDIS_CONNECTION_STRING before running Redis integration tests.");
        }

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["ConnectionStrings:Redis"] =
                        redisConnectionString
                })
            .Build();

        var services = new ServiceCollection();

        services.AddLogging();

        services.AddCaching(configuration);

        return services.BuildServiceProvider();
    }

    [Fact]
    public async Task GetOrCreateAsync_ShouldReturnCachedValue()
    {
        await using var provider = CreateServiceProvider();

        var cache = provider.GetRequiredService<ICacheService>();

        var key = $"test:{Guid.NewGuid()}";

        var factoryCalls = 0;

        ValueTask<string> Factory(CancellationToken _)
        {
            factoryCalls++;

            return ValueTask.FromResult("cached-value");
        }

        var firstResult = await cache.GetOrCreateAsync(
            key,
            Factory);

        var secondResult = await cache.GetOrCreateAsync(
            key,
            _ => ValueTask.FromResult("new-value"));

        Assert.Equal("cached-value", firstResult);
        Assert.Equal("cached-value", secondResult);
        Assert.Equal(1, factoryCalls);

        await cache.RemoveAsync(key);
    }

    [Fact]
    public async Task GetOrCreateAsync_ShouldShareCacheAcrossServiceProviders()
    {
        var key = $"test:distributed:{Guid.NewGuid()}";

        await using var firstProvider = CreateServiceProvider();

        var firstCache =
            firstProvider.GetRequiredService<ICacheService>();

        var firstResult = await firstCache.GetOrCreateAsync(
            key,
            _ => ValueTask.FromResult("redis-value"));

        Assert.Equal("redis-value", firstResult);

        // Create another provider with a separate local memory cache.
        await using var secondProvider = CreateServiceProvider();

        var secondCache =
            secondProvider.GetRequiredService<ICacheService>();

        var secondResult = await secondCache.GetOrCreateAsync(
            key,
            _ => ValueTask.FromException<string>(
                new InvalidOperationException(
                    "The factory should not execute.")));

        Assert.Equal("redis-value", secondResult);

        await secondCache.RemoveAsync(key);
    }

    [Fact]
    public async Task RemoveAsync_ShouldInvalidateCacheEntry()
    {
        await using var provider = CreateServiceProvider();

        var cache = provider.GetRequiredService<ICacheService>();

        var key = $"test:remove:{Guid.NewGuid()}";

        await cache.GetOrCreateAsync(
            key,
            _ => ValueTask.FromResult("old-value"));

        await cache.RemoveAsync(key);

        var result = await cache.GetOrCreateAsync(
            key,
            _ => ValueTask.FromResult("new-value"));

        Assert.Equal("new-value", result);

        await cache.RemoveAsync(key);
    }

    [Fact]
    public async Task RemoveByTagAsync_ShouldInvalidateTaggedEntries()
    {
        await using var provider = CreateServiceProvider();

        var cache = provider.GetRequiredService<ICacheService>();

        var tag = $"test-tag:{Guid.NewGuid()}";

        var firstKey = $"test:first:{Guid.NewGuid()}";
        var secondKey = $"test:second:{Guid.NewGuid()}";

        await cache.GetOrCreateAsync(
            firstKey,
            _ => ValueTask.FromResult("first-value"),
            tags: [tag]);

        await cache.GetOrCreateAsync(
            secondKey,
            _ => ValueTask.FromResult("second-value"),
            tags: [tag]);

        await cache.RemoveByTagAsync(tag);

        var firstResult = await cache.GetOrCreateAsync(
            firstKey,
            _ => ValueTask.FromResult("first-new-value"));

        var secondResult = await cache.GetOrCreateAsync(
            secondKey,
            _ => ValueTask.FromResult("second-new-value"));

        Assert.Equal("first-new-value", firstResult);
        Assert.Equal("second-new-value", secondResult);

        await cache.RemoveAsync(firstKey);
        await cache.RemoveAsync(secondKey);
    }
}
