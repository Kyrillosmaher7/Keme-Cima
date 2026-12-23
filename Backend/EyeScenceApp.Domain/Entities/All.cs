// using System.ComponentModel.DataAnnotations;
// using EyeScenceApp.Domain.Enums;
// using Microsoft.AspNetCore.Identity;
// using System.Numerics;
// using System.ComponentModel.DataAnnotations.Schema;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Text;
// using System.Threading.Tasks;
// using System.Runtime.CompilerServices;
// using Microsoft.EntityFrameworkCore.Metadata.Internal;

// // Actor.cs
// namespace EyeScenceApp.Domain.Entities
// {
//     public class Actor : Cast
//     {
        
//         public int TotalMovies { get; set; }

//         public bool IsCurrentlyActive { get; set; }

//         public ActingStyle ActingStyle { get; set; }

//         public ICollection<MovieCast> MovieCasts { get; set; } = new HashSet<MovieCast>();

//     }

// }

// // ApplicationUser.cs

// namespace EyeScenceApp.Domain.Entities
// {
//     public class ApplicationUser : IdentityUser
//     {
//         [Required(ErrorMessage = "First Name is required.")]
//         [StringLength(100, ErrorMessage = "First Name cannot exceed 100 characters.")]
//         public string FirstName { get; set; } = string.Empty;

//         [Required(ErrorMessage = "Last Name is required.")]
//         [StringLength(100, ErrorMessage = "Last Name cannot exceed 100 characters.")]
//         public string LastName { get; set; } = string.Empty;

//         [Required(ErrorMessage = "Nationality is required.")]
//         public Nationality Nationality { get; set; }

//         [Required(ErrorMessage = "Age is required.")]
//         [Range(1, 120, ErrorMessage = "Age must be between 1 and 120.")]
//         public int Age { get; set; }

//         public string? code { get; set; }

//         // Navigation properties
//         public ICollection<Rate> Rates { get; set; } = new HashSet<Rate>();
//         public ICollection<Favorite> Favorites { get; set; } = new HashSet<Favorite>();
//         public ICollection<WatchList> WatchLists { get; set; } = new HashSet<WatchList>();
//         public virtual ICollection<UserRefreshToken> UserRefreshTokens { get; set; } = new HashSet<UserRefreshToken>();


//     }
// }

// // Award.cs

// namespace EyeScenceApp.Domain.Entities
// {
//     public class Award
//     {
//         public Guid Id { get; set; }
//         public string Name { get; set; } = string.Empty;
//         public Guid PosterId { get; set; }
//         public DateTime AwardedDate { get; set; }
//         public string Category { get; set; } = string.Empty;
//         public string Organization { get; set; } = string.Empty;
//         public Image Image { get; set; }
//     }
// }

// // Cast.cs
// namespace EyeScenceApp.Domain.Entities
// {
//     public class Cast:Celebrity
//     {
//     }
// }

// // CelebirtyAward.cs
// namespace EyeScenceApp.Domain.Entities
// {
//     public class CelebirtyAward:Award
//     {
//         public ICollection<CelebirtyAwards> celebirties { get; set; }
//     }
// }

// // CelebirtyAwards.cs

// namespace EyeScenceApp.Domain.Entities
// {
//     public class CelebirtyAwards
//     {
//         public Guid AwardId { get; set; }
//         public Guid Celebirtyid { get; set; }

//         [Required]
//         [Range(minimum: 1950, maximum: 2030)]
//         public int Year { get; set; }
//         [ForeignKey(nameof(Celebirtyid))]
//         public Celebrity Celebrity { get; set; }
//         [ForeignKey(nameof(AwardId))]
//         public CelebirtyAward Award { get; set; }
//     }
// }

// // CelebirtyImages.cs

// namespace EyeScenceApp.Domain.Entities
// {
//     public class CelebirtyImages
//     {
//         public Guid ImageId { get; set; }
//         public Guid CelebirtyId { get; set; }
//         public Celebrity Celebrity { get; set; } 
//         public Image Image { get; set; } 
//     }
// }

// // Celebrity.cs

// namespace EyeScenceApp.Domain.Entities
// {
//     public class Celebrity
//     {
     
//         public Guid Id { get; set; }

//         [Required]
//         [StringLength(100, MinimumLength = 2)]
//         public string FirstName { get; set; } = string.Empty;

//         [StringLength(100)]
//         public string MiddleName { get; set; } = string.Empty;

//         [Required]
//         [StringLength(100, MinimumLength = 2)]
//         public string LastName { get; set; } = string.Empty;

//         [StringLength(1000)]
//         public string Bio { get; set; } = string.Empty;

//         [Required]
//         [DataType(DataType.Date)]
//         public DateTime BirthDate { get; set; }

//         [Required]
//         public Nationality Nationality { get; set; }

//         [Required]
//         public Gender Sex { get; set; }

//         public ICollection<CelebirtyAwards> Awards {  get; set; }
//         public ICollection<CelebirtyImages> Images { get; set; } = new HashSet<CelebirtyImages>();

//     }
// }

// // Crew.cs
// namespace EyeScenceApp.Domain.Entities
// { 
//     public class Crew:Celebrity
//     {
//         public ICollection<WorksOn> WorksOn { get; set; } = new HashSet<WorksOn>();
//     }
// }

// // DigitalContent.cs
// namespace EyeScenceApp.Domain.Entities
// {
//     public  class DigitalContent
//     {
      
//         public Guid Id { get; set; }

//         [Required]
//         [StringLength(255, MinimumLength = 3)]
//         public string Title { get; set; } = string.Empty;

//         [Required]
//         [StringLength(2500, MinimumLength = 10)]
//         public string ShortDescription { get; set; }    = string.Empty;

//         [Required]
//         public Nationality CountryOfOrigin { get; set; }

//         [Required]
//         [Range(30, 240, ErrorMessage = "Duration must be between 30 and 240 minutes.")]
//         public int DurationByMinutes { get; set; }

//         [Required]
//         [Range(1900, 2025, ErrorMessage = "Release year must be between 1900 and 2025.")]
//         public int ReleaseYear { get; set; }

//         [Required]
//         public Guid PosterId { get; set; }

//         [Range(0.0, 5.0, ErrorMessage = "Rate must be between 0 and 5.")]
//         public double Rate { get; set; } = 0;

//         [Required]
//         public DateTime UploadingDate { get; set; } = DateTime.UtcNow;

//         public Image Image { get; set; } 
//         public ICollection<Rate> Ratings { get; set; }
//         public ICollection<DigitalContentGenres> Genres { get; set; }
//         public ICollection<Favorite> FavoriteMovies { get; set; }
//         public ICollection<WatchList> WatchListMovies { get; set; }
//         public ICollection<MovieCast> MovieCasts { get; set; }
//         public ICollection<WorksOn> WorksOn { get; set; }
//         public ICollection<DigitalContentAwards> Awards { get; set; }
//     }


// }

// // DigitalContentAward.cs
// namespace EyeScenceApp.Domain.Entities
// {
//     public class DigitalContentAward:Award
//     {
//         public ICollection<DigitalContentAwards> DigitalContents { get; set; }
//     }
// }

// // DigitalContentAwards.cs

// namespace EyeScenceApp.Domain.Entities
// {
//     public class DigitalContentAwards
//     {
//         public Guid AwardId { get; set; }
//         public Guid DigitalContentId { get; set; }

//         [Range(minimum: 1950, maximum: 2030)]
//         public int Year { get; set; }

//         [ForeignKey(nameof(DigitalContentId))]
//         public DigitalContent DigitalContent { get; set; }

//         [ForeignKey(nameof(AwardId))]
//         public DigitalContentAward Award { get; set; }
//     }
// }

// // DigitalContentGenres.cs

// namespace EyeScenceApp.Domain.Entities
// {
//     public class DigitalContentGenres
//     {
//         public byte GenreId { get; set; }
//         public Genre Genre { get; set; }
        
//         public Guid DigitalContentId { get; set; }
//         public DigitalContent DigitalContent { get; set; }
        
//         public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
//         public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

//     }
// }

// // Director.cs
// namespace EyeScenceApp.Domain.Entities
// {
//     public class Director : Crew
//     {
//         public int DirectedMoviesCount { get; set; }

//         [StringLength(500)]
//         public string VisionStatement { get; set; } = string.Empty;
//     }

// }

// // Editor.cs
// namespace EyeScenceApp.Domain.Entities
// {

//     public class Editor : Crew
//     {
//             public int EditedProjectsCount { get; set; }

//             public EditingTechniques EditingTechniques { get; set; }

//      }

// }

// // Episode.cs
// namespace EyeScenceApp.Domain.Entities
// {
//     public class Episode 
//     {
//         public Guid Id { get; set; }
//         [Required]
//         public  Guid posterId { get; set; }
//         [Required]
//         [StringLength(255, MinimumLength = 3)]
//         public string Title { get; set; } = string.Empty;

//         [Required]
//         [StringLength(2500, MinimumLength = 10)]
//         public string ShortDescription { get; set; } = string.Empty;
//         [Required]
//         [Range(30, 240, ErrorMessage = "Duration must be between 30 and 240 minutes.")]
//         public int DurationByMinutes { get; set; }
//         [Required]
//         [Range(1, int.MaxValue, ErrorMessage = "Season number must be a positive number.")]
//         public int Season { get; set; }

//         [Required]
//         [Range(1, int.MaxValue, ErrorMessage = "Episode number must be a positive number.")]
//         public int EpisodeNumber { get; set; }

//         public Guid SeriesId { get; set; }

//         [ForeignKey(nameof(SeriesId))]
//         public Series Series { get; set; }

//         public Image poster { set; get; }
//     }
// }

// // Favorite.cs

// namespace EyeScenceApp.Domain.Entities
// {
//     public class Favorite
//     {
//         [Required]
//         public string UserId { get; set; } = string.Empty;

//         public Guid DigitalContentId { get; set; }
//         // Navigation properties
//         [ForeignKey(nameof(UserId))]
//         public ApplicationUser User { get; set; }

//         [ForeignKey(nameof(DigitalContentId))]
//         public DigitalContent DigitalContent { get; set; }
//     }
// }

// // Genre.cs

// namespace EyeScenceApp.Domain.Entities
// {
//     public class Genre
//     {
//         [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
//         public byte Id { get; set; }
//         [Required]
//         [MaxLength(255)]
//         [MinLength(3)]
//         [Display(Name = "Category Name ")]
//         public string Name { get; set; } = string.Empty;
//         public Guid PosterId { get; set; }
//         public ICollection<DigitalContentGenres> contents { get; set; }
//         public Image Image { set; get; }
        
//     }
// }

// // Image.cs

// namespace EyeScenceApp.Domain.Entities
// {
//     public class Image
//     {
//         public Guid Id { get; set; }
//         public string Url { get; set; } = string.Empty;
//         public bool IsPrimary { get; set; } = false;
//         public Award award { get; set; } = new Award();
//         public Genre genre { get; set; } = new Genre();
//         public DigitalContent DigitalContent { get; set; }
//         public Episode Episode { get; set; }
//         public ICollection<CelebirtyImages> CelebirtyImages { get; set; } = new HashSet<CelebirtyImages>();
       
//     }
// }

// // Movie.cs

// namespace EyeScenceApp.Domain.Entities
// {
//     public class Movie : DigitalContent
//     {
//         public int Revenues { get; set; }
//     }
// }

// // MovieCast.cs

// namespace EyeScenceApp.Domain.Entities
// {


//     public class MovieCast
//     {
//         [Key]
//         [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
//         public Guid Id { get; set; }

//         public Guid DigitalContentId { get; set; }

//         [ForeignKey(nameof(DigitalContentId))]
//         public DigitalContent DigitalContent { get; set; }

//         public Guid ActorId { get; set; }

//         [ForeignKey(nameof(ActorId))]
//         public Actor Actor { get; set; }

//         [Required]
//         [MaxLength(500)]
//         public string RoleName { get; set; } = string.Empty;
//     }


// }

// // Producer.cs
// namespace EyeScenceApp.Domain.Entities
// {
//     public class Producer : Crew
//     {
//         public int ProducedProjectsCount { get; set; }

//         public decimal TotalBoxOfficeRevenue { get; set; }

//     }

// }

// // Rate.cs
// namespace EyeScenceApp.Domain.Entities
// {
//     public class Rate
//     {
//         [Key]
//         [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
//         public Guid Id { get; set; }

//         [Required]
//         [Range(0, 5, ErrorMessage = "Rating value must be between 0 and 5.")]
//         public double Value { get; set; }

//         [StringLength(1000, ErrorMessage = "Review cannot exceed 1000 characters.")]
//         public string? Review { get; set; }
//         public int LikesCount { get; set; }
//         public int DislikesCount { get; set; }

//         public string UserId { get; set; } = string.Empty;
//         public Guid DigitalContentId { get; set; }
//         public DateTime Date { get; set; } = DateTime.UtcNow; // Default value

//         // Navigation properties
//         [ForeignKey(nameof(UserId))]
//         public ApplicationUser User { get; set; }

//         [ForeignKey(nameof(DigitalContentId))]
//         public DigitalContent DigitalContent { get; set; }
//     }
// }

// // Series.cs

// namespace EyeScenceApp.Domain.Entities
// {
//     public class Series : DigitalContent
//     {
//         [Required]
//         [Range(1, int.MaxValue, ErrorMessage = "Seasons count must be a positive number.")]
//         public int SeasonsCount { get; set; }

//         [Required]
//         [Range(1, int.MaxValue, ErrorMessage = "Episodes count must be a positive number.")]
//         public int EpisodesCount { get; set; }
//     }
// }

// // SingleDocumentary.cs
// namespace EyeScenceApp.Domain.Entities
// {
//     public class SingleDocumentary : DigitalContent
//     {
//     }

// }

// // SoundDesigner.cs

// namespace EyeScenceApp.Domain.Entities
// {
//     public class SoundDesigner : Crew
//     {
    
//      [StringLength(500)]
//       public string KnownForSoundtracks { get; set; } = string.Empty;
  
//       }
// }

// // UserRefreshToken.cs

// namespace EyeScenceApp.Domain.Entities
// {
//     public class UserRefreshToken
//     {
//         [Key]
//         [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
//         public int Id { get; set; }
//         public string UserId { get; set; }
//         public string? Token { get; set; }
//         public string? RefreshToken { get; set; }
//         public string? JwtId { get; set; }
//         public bool IsUsed { get; set; }
//         public bool IsRevoked { get; set; }
//         public DateTime AddedTime { get; set; }
//         public DateTime ExpiryDate { get; set; }
//         [ForeignKey(nameof(UserId))]
//         [InverseProperty(nameof(ApplicationUser.UserRefreshTokens))]
//         public virtual ApplicationUser? user { get; set; }
//     }
// }

// // WatchList.cs

// namespace EyeScenceApp.Domain.Entities
// {
//     public class WatchList
//     {
//         [Required]
//         public string UserId { get; set; } = string.Empty;
//         public Guid DigitalContentId { get; set; }
//         // Navigation properties
//         [ForeignKey(nameof(UserId))]
//         public ApplicationUser User { get; set; }
//         [ForeignKey(nameof(DigitalContentId))]
//         public DigitalContent DigitalContent { get; set; }
//     }
// }

// // WorksOn.cs

// namespace EyeScenceApp.Domain.Entities
// {
  

//     public class WorksOn
//     {
//         [Key]
//         [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
//         public int Id { get; set; }

//         /// <summary>
//         /// The ID of the digital content.
//         /// </summary>
//         public Guid DigitalContentId { get; set; }

//         [ForeignKey(nameof(DigitalContentId))]
//         public DigitalContent DigitalContent { get; set; }

//         /// <summary>
//         /// The ID of the crew.
//         /// </summary>
//         public Guid CrewId { get; set; }

//         [ForeignKey(nameof(CrewId))]
//         public Crew Crew { get; set; }
 
//     }

// }

// // Writer.cs

// namespace EyeScenceApp.Domain.Entities
// {
//     public class Writer : Crew
//     {

//         public bool IsScreenwriter { get; set; }

//         public WritingStyle WritingStyle { get; set; }
//     }

// }
