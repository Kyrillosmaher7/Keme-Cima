namespace EyeScenceApp.Application.DTOs.ApplicationUser
{
    public class PrivacySettingsDTO
    {
        public bool IsWatchedHistoryPublic { get; set; }

        public bool IsWatchListPublic { get; set; }

        public bool IsRatingsPublic { get; set; }

        public bool IsFavoritesPublic { get; set; }
    }
}
