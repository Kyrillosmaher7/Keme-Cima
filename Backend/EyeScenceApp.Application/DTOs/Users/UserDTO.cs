
using EyeScenceApp.Domain.Enums;

namespace EyeScenceApp.Application.DTOs.ApplicationUser
{
    public class UserDTO
    {
        public string Id { set; get; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public Nationality Nationality { get; set; }
        public string PhoneNumber { get; set; }
        public int Age { get; set; }
        public int RatesCount { get; set; }
        public int WatchListCount { get; set; }
        public int WatchedHistoryCount { get; set; }
        public int FavoritesCount { get; set; }
        public bool IsWatchedHistoryPublic { get; set; }

        public bool IsWatchListPublic { get; set; }

        public bool IsRatingsPublic { get; set; }
        public bool IsFavoritesPublic { get; set; }


    }
}