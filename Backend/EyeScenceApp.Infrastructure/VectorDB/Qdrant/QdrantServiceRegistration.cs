
using EyeScenceApp.Domain.Shared;
using Qdrant.Client;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;


namespace EyeScenceApp.Infrastructure.VectorDb.Qdrant
{
    public static class QdrantServiceRegistration
    {
        public static IServiceCollection AddQdrantServices(this IServiceCollection services, IConfiguration configuration)
        {
            services
                .AddOptions<QdrantOptions>()
                .Bind(configuration.GetSection(nameof(QdrantOptions)))
                .Validate(
                    options =>
                        Uri.TryCreate(
                            options.Endpoint,
                            UriKind.Absolute,
                            out var uri
                        ) &&
                        uri.Scheme == Uri.UriSchemeHttps &&
                        !string.IsNullOrWhiteSpace(options.ApiKey) &&
                        !string.IsNullOrWhiteSpace(options.CollectionName) &&
                        options.VectorSize > 0,
                    "Invalid Qdrant configuration."
                )
                .ValidateOnStart();

            services.AddSingleton<QdrantClient>(serviceProvider =>
            {
                var options = serviceProvider
                    .GetRequiredService<IOptions<QdrantOptions>>()
                    .Value;

                var endpoint = new Uri(options.Endpoint);

                return new QdrantClient(
                    host: endpoint.Host,
                    port: 6334,
                    https: true,
                    apiKey: options.ApiKey
                );
            });

            return services;
        }
    }


}