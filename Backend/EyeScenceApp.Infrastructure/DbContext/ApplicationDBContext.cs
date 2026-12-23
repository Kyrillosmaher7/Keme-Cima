using EyeScenceApp.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace EyeScenceApp.Infrastructure.DbContext
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext() { }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        // DbSets for all entities

        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<Award> Awards { get; set; }
        public DbSet<Celebrity> Celebrities { get; set; }
        public DbSet<CelebirtyAward> CelebirtyAwards { get; set; }
        public DbSet<CelebirtyAwards> CelebirtyAwardsJoin { get; set; }
        public DbSet<DigitalContent> DigitalContents { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<DigitalContentAward> DigitalContentAwards { get; set; }
        public DbSet<DigitalContentAwards> DigitalContentAwardsJoin { get; set; }
        public DbSet<DigitalContentGenres> DigitalContentGenres { get; set; }
        public DbSet<DigitalContentIndexingCheckpoint> DigitalContentIndexingCheckpoints { get; set; }
        public DbSet<Episode> Episodes { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Rate> Rates { get; set; }
        public DbSet<RatesReactions> RatesReactions { get; set; }
        public DbSet<Role> DepartmentRoles { get; set; }
        public DbSet<Series> Series { get; set; }
        public DbSet<SingleDocumentary> SingleDocumentaries { get; set; }
        public DbSet<WatchList> WatchLists { get; set; }
        public DbSet<WatchedByUser> WatchedByUser { get; set; }
        public DbSet<WorksOn> WorksOn { get; set; }
        public DbSet<Image> Image { get; set; }
        public DbSet<DigitalContentAward> DigitalContentAwardEntities { get; set; }
        public DbSet<ProductionCompany> ProductionCompanies { get; set; }
        public DbSet<DigitalContentProductionCompany> DigitalContentProductionCompanies { get; set; }
        public DbSet<UserRefreshToken> UserRefreshTokens { get; set; }
        public DbSet<UserContentInteraction> UserContentInteractions { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<DigitalContent>().ToTable("DigitalContents");
            modelBuilder.Entity<Movie>().ToTable("Movie");
            modelBuilder.Entity<Series>().ToTable("Series");
            modelBuilder.Entity<SingleDocumentary>().ToTable("SingleDocumentary");
            modelBuilder.Entity<DigitalContentAward>().ToTable("DigitalContentAward");
            modelBuilder.Entity<CelebirtyAward>().ToTable("CelebirtyAward");
            modelBuilder.Entity<Role>().ToTable("DepartmentRoles");
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}