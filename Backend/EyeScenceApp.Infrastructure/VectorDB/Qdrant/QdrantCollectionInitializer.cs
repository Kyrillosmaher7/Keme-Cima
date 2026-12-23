using EyeScenceApp.Domain.Shared;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Qdrant.Client;
using Qdrant.Client.Grpc;

namespace EyeScenceApp.Infrastructure.VectorDb.Qdrant
{
    public sealed class QdrantCollectionInitializer : IHostedService
    {
        private readonly QdrantClient _qdrantClient;
        private readonly QdrantOptions _options;
        private readonly ILogger<QdrantCollectionInitializer> _logger;

        public QdrantCollectionInitializer(QdrantClient qdrantClient,IOptions<QdrantOptions> options, ILogger<QdrantCollectionInitializer> logger)
        {
            _qdrantClient = qdrantClient;
            _options = options.Value;
            _logger = logger;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Checking Qdrant collection: {CollectionName}",_options.CollectionName);

          

            var collectionExists = await _qdrantClient.CollectionExistsAsync(_options.CollectionName,cancellationToken);

            if (collectionExists)
            {
                _logger.LogInformation("Qdrant collection {CollectionName} already exists.", _options.CollectionName);
                return;
            }

            _logger.LogInformation("Creating Qdrant collection: {CollectionName}",_options.CollectionName);

            await _qdrantClient.CreateCollectionAsync( collectionName: _options.CollectionName,
                vectorsConfig: new VectorParams
                {
                    Size = _options.VectorSize,
                    Distance = Distance.Cosine
                },
                cancellationToken: cancellationToken);

            _logger.LogInformation( "Qdrant collection {CollectionName} created successfully.",_options.CollectionName);
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}