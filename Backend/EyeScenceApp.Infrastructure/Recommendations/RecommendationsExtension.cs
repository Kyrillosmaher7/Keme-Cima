using EyeScenceApp.Application.Commen;
using EyeScenceApp.Application.Features.Recommendations.Hybrid;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using EyeScenceApp.Infrastructure.Recommendations;
using EyeScenceApp.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EyeScenceApp.Infrastructure
{
    public static class RecommendationsSystemExtension
    {
        public static IServiceCollection AddRecommendationsSystemExtension(this IServiceCollection services, IConfiguration configuration)
        {
            var options = new RecommendationOptions();
            configuration.GetSection(RecommendationOptions.SectionName).Bind(options);
            services.AddSingleton(options);

            services.AddSingleton<HybridRecommender>();
            services.AddSingleton<RecommendationModelStore>();

            services.AddScoped<IRecommendationDataReader, RecommendationDataReader>();
            services.AddScoped<IRecommendationService, RecommendationService>();
            services.AddScoped<IUserContentInteractionRepository, UserContentInteractionRepository>();

            services.AddHostedService<RecommendationTrainingBackgroundService>();

            return services;
        }
    }
}
