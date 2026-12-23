
using EyeScenceApp.Application.IServices;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EyeScenceApp.Infrastructure.Caching;

public static class CacheServiceExtensions
{
    public static IServiceCollection AddCaching(this IServiceCollection services, IConfiguration configuration)
    {
        var redisConnectionString =
            configuration.GetConnectionString("Redis");

        if (string.IsNullOrWhiteSpace(redisConnectionString))
        {
            throw new InvalidOperationException(
                "Redis connection string is not configured.");
        }

        // Register Redis as the distributed cache provider.
        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = redisConnectionString;
            options.InstanceName = "EyeScenceApp:";
        });

        // Register HybridCache (L1 + L2).
        services.AddHybridCache();

        // Register the application's caching abstraction.
        services.AddSingleton<ICacheService, CacheService>();

        return services;
    }
}


