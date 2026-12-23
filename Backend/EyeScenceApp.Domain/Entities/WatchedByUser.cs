using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EyeScenceApp.Domain.Entities
{
    /// <summary>
    /// Represents a digital content item watched by an application user.
    /// </summary>
    public class WatchedByUser
    {
        /// <summary>
        /// Gets or sets the unique identifier of the viewing history record.
        /// </summary>
        [Key]
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the watched digital content.
        /// </summary>
        [Required]
        public Guid DigitalContentId { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user who watched the content.
        /// </summary>
        [Required]
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the date and time when the content was added to viewing history.
        /// </summary>
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets or sets the user associated with this viewing history record.
        /// </summary>
        [ForeignKey(nameof(UserId))]
        public ApplicationUser User { get; set; } = null!;

        /// <summary>
        /// Gets or sets the digital content associated with this record.
        /// </summary>
        [ForeignKey(nameof(DigitalContentId))]
        public DigitalContent DigitalContent { get; set; } = null!;
    }
}