using EyeScenceApp.Domain.Enums;

namespace EyeScenceApp.Domain.Entities
{
    public class UserContentInteraction
    {
        public Guid Id { get; set; }

        public string UserId { get; set; } = null!;

        public Guid DigitalContentId { get; set; }

        public InteractionType InteractionType { get; set; }

        public float? RatingValue { get; set; }
        public double Strength { get; set; }

        public DateTime OccurredAt { get; set; }

        public int InteractionCount { get; set; }

        public virtual ApplicationUser User { get; set; } = null!;

        public virtual DigitalContent DigitalContent { get; set; } = null!;
    }

}