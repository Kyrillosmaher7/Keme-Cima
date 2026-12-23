
using EyeScenceApp.Application.DTOs.DigitalContent;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Infrastructure.DbContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EyeScenceApp.Infrastructure.VectorDb.Indexing
{
    public sealed class DigitalContentIndexingService
    {
        private const int CheckpointId = 1;

        private readonly ApplicationDbContext _dbContext;
        private readonly DigitalContentVectorIndexer _vectorIndexer;
        private readonly ILogger<DigitalContentIndexingService> _logger;

        public DigitalContentIndexingService(
            ApplicationDbContext dbContext,
            DigitalContentVectorIndexer vectorIndexer,
            ILogger<DigitalContentIndexingService> logger)
        {
            _dbContext = dbContext;
            _vectorIndexer = vectorIndexer;
            _logger = logger;
        }

        public async Task RunInitialIndexingAsync(
            int batchSize = 8,
            CancellationToken cancellationToken = default)
        {
            if (batchSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(batchSize));

            // Atomically claim the indexing job.
            // This prevents two API requests from starting it simultaneously.
            var startedAt = DateTime.UtcNow;

            var claimed = await _dbContext.DigitalContentIndexingCheckpoints
                .Where(x => x.Id == CheckpointId &&
                            x.Status != IndexingStatus.Running)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.Status, IndexingStatus.Running)
                    .SetProperty(x => x.StartedAt, startedAt)
                    .SetProperty(x => x.UpdatedAt, startedAt)
                    .SetProperty(x => x.CompletedAt, (DateTime?)null)
                    .SetProperty(x => x.LastError, (string?)null),
                    cancellationToken);

            if (claimed == 0)
            {
                throw new InvalidOperationException(
                    "Indexing is already running or the checkpoint record does not exist.");
            }

            _logger.LogInformation(
                "Initial digital content indexing started.");

            try
            {
                var checkpoint = await _dbContext
                    .DigitalContentIndexingCheckpoints
                    .AsNoTracking()
                    .SingleAsync(
                        x => x.Id == CheckpointId,
                        cancellationToken);

                var lastProcessedId = checkpoint.LastProcessedId;

                while (true)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    var result = await _vectorIndexer.IndexBatchAsync(
                        lastProcessedId,
                        batchSize,
                        cancellationToken);

                    // No more records to index.
                    if (result.IndexedCount == 0)
                        break;

                    if (result.LastProcessedId == null)
                    {
                        throw new InvalidOperationException(
                            "The indexer returned a batch without a last processed ID.");
                    }

                    // Persist progress only after Qdrant successfully
                    // acknowledges the batch upload.
                    var updatedAt = DateTime.UtcNow;

                    await _dbContext.DigitalContentIndexingCheckpoints
                        .Where(x => x.Id == CheckpointId &&
                                    x.Status == IndexingStatus.Running)
                        .ExecuteUpdateAsync(setters => setters
                            .SetProperty(
                                x => x.LastProcessedId,
                                result.LastProcessedId)
                            .SetProperty(
                                x => x.TotalIndexed,
                                x => x.TotalIndexed + result.IndexedCount)
                            .SetProperty(x => x.UpdatedAt, updatedAt),
                            cancellationToken);

                    lastProcessedId = result.LastProcessedId;

                    _logger.LogInformation(
                        "Indexed {BatchCount} content records. Last ID: {LastId}",
                        result.IndexedCount,
                        lastProcessedId);
                }

                var completedAt = DateTime.UtcNow;

                await _dbContext.DigitalContentIndexingCheckpoints
                    .Where(x => x.Id == CheckpointId)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(x => x.Status, IndexingStatus.Completed)
                        .SetProperty(x => x.CompletedAt, completedAt)
                        .SetProperty(x => x.UpdatedAt, completedAt),
                        cancellationToken);

                _logger.LogInformation(
                    "Initial digital content indexing completed.");
            }
            catch (Exception exception)
            {
                var errorMessage = exception.Message.Length > 2000
                    ? exception.Message[..2000]
                    : exception.Message;

                try
                {
                    await _dbContext.DigitalContentIndexingCheckpoints
                        .Where(x => x.Id == CheckpointId)
                        .ExecuteUpdateAsync(setters => setters
                            .SetProperty(x => x.Status, IndexingStatus.Failed)
                            .SetProperty(x => x.LastError, errorMessage)
                            .SetProperty(x => x.UpdatedAt, DateTime.UtcNow),
                            CancellationToken.None);
                }
                catch (Exception checkpointException)
                {
                    _logger.LogError(
                        checkpointException,
                        "Failed to update the indexing checkpoint after an indexing failure.");
                }

                _logger.LogError(
                    exception,
                    "Digital content indexing failed.");

                throw;
            }
        }
    }
}
