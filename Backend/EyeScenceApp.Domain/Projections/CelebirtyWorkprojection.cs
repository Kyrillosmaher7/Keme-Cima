
namespace EyeScenceApp.Domain.ProjectedModels
{
    public class CelebirtyWorkprojection
    {
        public Guid Id {get;set;}
        public Guid  DigitalContentId { get; set; }
        public required string DigitalContentTitle { get; set; }
        public double WorkRate {get;set;}
        public string? PosterUrl {get;set;}
        public Guid CelebirtyId { get; set; }
        public required string  Role { get; set; }
        
    }
    
}