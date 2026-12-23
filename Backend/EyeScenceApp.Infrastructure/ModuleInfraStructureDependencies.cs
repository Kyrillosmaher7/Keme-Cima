using EyeScenceApp.Application.Commen;
using EyeScenceApp.Application.Features.SimilaritySearch.Interfaces;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Bases;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using EyeScenceApp.Domain.Shared;
using EyeScenceApp.Infrastructure.Caching;
using EyeScenceApp.Infrastructure.DbContext;
using EyeScenceApp.Infrastructure.Repositories;
using EyeScenceApp.Infrastructure.Services;
using EyeScenceApp.Infrastructure.VectorDb.Embeddings;
using EyeScenceApp.Infrastructure.VectorDb.Indexing;
using EyeScenceApp.Infrastructure.VectorDb.Qdrant;
using EyeScenceApp.Infrastructure.VectorDB.Searching;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EyeScenceApp.Infrastructure
{
    public static class ModuleInfraStructureDependencies
    {
        public static IServiceCollection AddInfrastructureDependencies(this IServiceCollection services, IConfiguration configuration)
        {


            // Register Repositories
            services.AddTransient(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            services.AddTransient<IAwardRepository, AwardRepository>();
            services.AddTransient<ICelebirtyRepository, CelebirtyRepository>();
            services.AddTransient<IGenreRepository, GenreRepository>();
            services.AddTransient<IMovieRepository, MovieRepository>();
            services.AddTransient<IRatingRepository, RateRepository>();
            services.AddTransient<ISeriesRepository, SeriesRepository>();
            services.AddTransient<IEpisodeRepository, EpisodeRepository>();
            services.AddTransient<ISingleDocumentaryRepository, SingleDocumentaryRepository>();
            services.AddTransient<IFavoriteRepository, FavoriteRepository>();
            services.AddTransient<IWatchListRepository, WatchListRepository>();
            services.AddTransient<IWatchedyUserRepository, WatchedByUserRepository>();
            services.AddTransient<IApplicationUserRepository, UserRepository>();
            services.AddTransient<IImageRepository, ImageRepository>();
            services.AddTransient<IDigitalContentRepository, DigitalContentRepository>();
            services.AddTransient<IRefreshTokenRepository, ResfreshTokenRepository>();
            services.AddTransient<IRoleRepository, RoleRepository>();
            services.AddTransient<IDepartmentRepository, DepartmentRepository>();
            services.AddTransient<IRateReactionsRepository, RateReactionsRepository>();

            // Register services 
            services.AddTransient<IImageUploaderService, ImageUploaderService>();
            services.AddTransient<IEmailService, EmailService>();
            services.AddTransient<IAuthenticationService, AuthenticationService>();
            services.AddTransient<ICelebirtyService, CelebirtyService>();
            services.AddTransient<IGenreService, GenreService>();
            services.AddTransient<IFavoritesService, FavoritesService>();
            services.AddTransient<IWatchListService, WatchListService>();
            services.AddTransient<IRateService, RateService>();
            services.AddTransient<IDigitalContentService, DigitalContentService>();
            services.AddTransient<ISingleDocumantryService, SingleDocumantryService>();
            services.AddTransient<IMovieService, MovieService>();
            services.AddTransient<ISeriesService, SeriesService>();
            services.AddTransient<IAwardService, AwardService>();
            services.AddTransient<IUserService, UserService>();
            services.AddTransient<IDepartmentService, DepartmentService>();
            services.AddTransient<IWatchedByUserService, WatchedByUserService>();
            services.AddHttpClient<IFacebookTokenValidator, FacebookTokenValidator>();


            services.AddIdentity<ApplicationUser, IdentityRole>(option =>
            {
                // Password settings.
                option.Password.RequireDigit = true;
                option.Password.RequireLowercase = true;
                option.Password.RequireNonAlphanumeric = true;
                option.Password.RequireUppercase = true;
                option.Password.RequiredLength = 6;
                option.Password.RequiredUniqueChars = 1;

                // Lockout settings.
                option.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                option.Lockout.MaxFailedAccessAttempts = 5;
                option.Lockout.AllowedForNewUsers = true;

                // User settings.
                option.User.AllowedUserNameCharacters =
                "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
                option.User.RequireUniqueEmail = true;
                option.SignIn.RequireConfirmedEmail = true;

            }).AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();


            // Cache Registration

            // services.AddScoped<ICacheService, CacheService>();
            // services.AddStackExchangeRedisCache(options =>
            // {
            //     options.Configuration =
            //         configuration.GetConnectionString("Redis");

            //     options.InstanceName = "EyeScenceApp:";
            // });
            // services.AddHybridCache();
            services.AddCaching(configuration);


            // Register CloudinaryService
            var cloudinary = new Cloudinaryx();
            configuration.GetSection("cloudinary").Bind(cloudinary);
            services.AddSingleton(cloudinary);


            // Email
            var emailSettings = new EmailSettings();
            configuration.GetSection(nameof(emailSettings)).Bind(emailSettings);
            services.AddSingleton(emailSettings);

            // Vector DB 
            services.AddQdrantServices(configuration);
            services.AddHostedService<QdrantCollectionInitializer>();
            services.AddHealthChecks().AddCheck<QdrantHealthCheck>("qdrant");
            // Embedding Model & Tokenizer
            services.Configure<EmbeddingModelOptions>(configuration.GetSection(EmbeddingModelOptions.SectionName));
            services.AddSingleton<E5Tokenizer>();
            services.AddSingleton<OnnxEmbeddingModel>();
            services.AddSingleton<E5EmbeddingService>();
            services.AddSingleton<IEmbeddingService>(sp => sp.GetRequiredService<E5EmbeddingService>());
            services.AddSingleton<IQueryEmbeddingService>(sp => sp.GetRequiredService<E5EmbeddingService>());

            // Indexing & Search Services

            services.AddScoped<IDigitalContentEmbeddingDataReader, DigitalContentEmbeddingDataReader>();
            services.AddSingleton<DigitalContentEmbeddingTextBuilder>();
            services.AddScoped<DigitalContentVectorIndexer>();
            services.AddScoped<DigitalContentIndexingService>();
            services.AddScoped<DigitalContentVectorIndexer>();
            services.AddScoped<DigitalContentIndexingService>();
            services.AddSingleton<IDigitalContentIndexingJobQueue, DigitalContentIndexingJobQueue>();
            services.AddHostedService<DigitalContentIndexingBackgroundService>();
            services.AddScoped<IDigitalContentSimilaritySearchService, DigitalContentSimilaritySearchService>();

            // Register Recommendations System
            services.AddRecommendationsSystemExtension(configuration);
            return services;
        }

    }
}
