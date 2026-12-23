
using EyeScenceApp.Domain.Enums;

namespace EyeScenceApp.Application.DTOs.Rates
{
    public class LikeRateDto
    {
        public Guid RateId { get; set; }
        public required  string UserId {get;set;}
        public ReactionType Reaction { get; set; } 
    }
    
}