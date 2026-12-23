using Microsoft.Extensions.Diagnostics.HealthChecks;
using Qdrant.Client;

namespace EyeScenceApp.Infrastructure.VectorDb.Qdrant
{
    public sealed class QdrantHealthCheck : IHealthCheck
    {
        private readonly QdrantClient _qdrantClient;

        public QdrantHealthCheck(QdrantClient qdrantClient)
        {
            _qdrantClient = qdrantClient;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            try
            {
                await _qdrantClient.ListCollectionsAsync(cancellationToken);

                return HealthCheckResult.Healthy("Qdrant Cloud is reachable.");
            }
            catch (Exception exception)
            {
                return HealthCheckResult.Unhealthy("Qdrant Cloud is unavailable.", exception);
            }
        }
    }

}