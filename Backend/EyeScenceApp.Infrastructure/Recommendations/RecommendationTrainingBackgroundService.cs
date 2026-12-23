using EyeScenceApp.Application.Features.Recommendations.Hybrid;
using EyeScenceApp.Application.IServices;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace EyeScenceApp.Infrastructure.Recommendations
{
    /// <summary>Retrains the recommendation model at startup and then periodically.</summary>
    public sealed class RecommendationTrainingBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopes;
        private readonly RecommendationOptions _options;
        private readonly ILogger<RecommendationTrainingBackgroundService> _logger;

        public RecommendationTrainingBackgroundService(
            IServiceScopeFactory scopes,
            RecommendationOptions options,
            ILogger<RecommendationTrainingBackgroundService> logger)
        {
            _scopes = scopes;
            _options = options;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await Task.Yield(); // never delay application startup

            var interval = TimeSpan.FromMinutes(Math.Max(1, _options.RetrainIntervalMinutes));
            using var timer = new PeriodicTimer(interval);

            do
            {
                try
                {
                    using var scope = _scopes.CreateScope();
                    await scope.ServiceProvider
                        .GetRequiredService<IRecommendationService>()
                        .RetrainAsync(stoppingToken);
                    _logger.LogInformation("Recommendation model retrained.");
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    return;
                }
                catch (Exception exception)
                {
                    // Keep serving the previous model and try again next cycle.
                    _logger.LogError(exception, "Recommendation training failed.");
                }
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
    }
}
