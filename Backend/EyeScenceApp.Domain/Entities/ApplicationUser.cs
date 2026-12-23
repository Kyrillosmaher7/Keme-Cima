
using EyeScenceApp.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace EyeScenceApp.Domain.Entities
{
    public class ApplicationUser : IdentityUser
    {
        [Required(ErrorMessage = "First Name is required.")]
        [StringLength(100, ErrorMessage = "First Name cannot exceed 100 characters.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last Name is required.")]
        [StringLength(100, ErrorMessage = "Last Name cannot exceed 100 characters.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nationality is required.")]
        public Nationality Nationality { get; set; }

        [Required(ErrorMessage = "Age is required.")]
        [Range(1, 120, ErrorMessage = "Age must be between 1 and 120.")]
        public int Age { get; set; }

        public string? code { get; set; }
        public DateTime? ResetPasswordCodeExpiry { get; set; }

        public int RatesCount { get; private set; }
        public int FavoritesCount { get; private set; }
        public int WatchListCount { get; private set; }
        public int WatchedHistoryCount { get; private set; }
        public bool IsWatchedHistoryPublic { get; set; } = true;
        public bool IsWatchListPublic { get; set; } = true;

        public bool IsRatingsPublic { get; set; } = true;
        public bool IsFavoritesPublic { get; set; } = true;

        // Navigation properties
        public ICollection<Rate> Rates { get; set; } = new HashSet<Rate>();

        public ICollection<Favorite> Favorites { get; set; } = new HashSet<Favorite>();

        public ICollection<WatchList> WatchLists { get; set; } = new HashSet<WatchList>();



        public virtual ICollection<UserRefreshToken> UserRefreshTokens { get; set; }
            = new HashSet<UserRefreshToken>();

        public virtual ICollection<RatesReactions> RatesReactions { get; set; }
            = new HashSet<RatesReactions>();

        // Rate counter methods
        public void IncreaseRatesCount()
        {
            RatesCount = checked(RatesCount + 1);
        }

        public void DecreaseRatesCount()
        {
            if (RatesCount <= 0)
                throw new InvalidOperationException("Rates count cannot be negative.");

            RatesCount--;
        }

        // WatchList counter methods
        public void IncreaseWatchListCount()
        {
            WatchListCount = checked(WatchListCount + 1);
        }

        public void DecreaseWatchListCount()
        {
            if (WatchListCount <= 0)
                throw new InvalidOperationException("WatchList count cannot be negative.");

            WatchListCount--;
        }
        public void ClearWatchListCount()
        {
            WatchListCount = 0;
        }

        // Watched history counter methods
        public void IncreaseWatchedHistoryCount()
        {
            WatchedHistoryCount = checked(WatchedHistoryCount + 1);
        }

        public void DecreaseWatchedHistoryCount()
        {
            if (WatchedHistoryCount <= 0)
                throw new InvalidOperationException("Watched history count cannot be negative.");

            WatchedHistoryCount--;
        }
        public void ClearWatchedHistoryCount()
        {
            WatchedHistoryCount = 0;
        }
        // Favorite counter methods
        public void IncreaseFavoritesCount()
        {
            FavoritesCount = checked(FavoritesCount + 1);
        }

        public void DecreaseFavoritesCount()
        {
            if (FavoritesCount <= 0)
                throw new InvalidOperationException("Favorites count cannot be negative.");

            FavoritesCount--;
        }
        public void ClearFavoritesCount()
        {
            FavoritesCount = 0;
        }


    }
}
