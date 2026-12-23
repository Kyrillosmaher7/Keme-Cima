
namespace EyeScenceApp.Application.DTOs.DigitalContent
{
    public sealed class DigitalContentIndexingStatusDto
    {
        public int TotalIndexed { get; set; }

        public Guid? LastProcessedId { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime? StartedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public DateTime? CompletedAt { get; set; }

        public string? LastError { get; set; }
    }
}
