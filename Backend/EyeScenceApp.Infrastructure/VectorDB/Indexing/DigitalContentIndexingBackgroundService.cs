
using EyeScenceApp.Application.Commen;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace EyeScenceApp.Infrastructure.VectorDb.Indexing
{
    public sealed class DigitalContentIndexingBackgroundService: BackgroundService
    {
        private readonly IDigitalContentIndexingJobQueue _jobQueue;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<DigitalContentIndexingBackgroundService> _logger;

        public DigitalContentIndexingBackgroundService(
            IDigitalContentIndexingJobQueue jobQueue,
            IServiceScopeFactory scopeFactory,
            ILogger<DigitalContentIndexingBackgroundService> logger)
        {
            _jobQueue = jobQueue;
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            _logger.LogInformation(
                "Digital content indexing background worker started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await _jobQueue.DequeueAsync(stoppingToken);

                    try
                    {
                        using var scope = _scopeFactory.CreateScope();

                        var indexingService = scope.ServiceProvider
                            .GetRequiredService<DigitalContentIndexingService>();

                        await indexingService.RunInitialIndexingAsync(
                            batchSize: 8,
                            cancellationToken: stoppingToken);
                    }
                    catch (OperationCanceledException)
                        when (stoppingToken.IsCancellationRequested)
                    {
                        _logger.LogWarning(
                            "Digital content indexing was interrupted because the application is stopping.");
                    }
                    catch (Exception exception)
                    {
                        _logger.LogError(
                            exception,
                            "Background digital content indexing failed.");
                    }
                    finally
                    {
                        _jobQueue.Release();
                    }
                }
                catch (OperationCanceledException)
                    when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
            }

            _logger.LogInformation(
                "Digital content indexing background worker stopped.");
        }
    }
}
