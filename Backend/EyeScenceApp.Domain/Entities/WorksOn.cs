using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EyeScenceApp.Domain.Entities
{
    public class WorksOn
    {
        [Key]
        public Guid Id { get; set; }

        /// <summary>
        /// The digital content associated with this work.
        /// </summary>
        public Guid DigitalContentId { get; set; }

        [ForeignKey(nameof(DigitalContentId))]
        public DigitalContent DigitalContent { get; set; } = null!;

        /// <summary>
        /// The celebrity who contributed to this digital content.
        /// </summary>
        public Guid CelebrityId { get; set; }

        [ForeignKey(nameof(CelebrityId))]
        public Celebrity Celebrity { get; set; } = null!;

        /// <summary>
        /// The role performed by the celebrity in this digital content.
        /// </summary>
        public Guid RoleId { get; set; }

        [ForeignKey(nameof(RoleId))]
        public Role Role { get; set; } = null!;

        public int DisplayOrder { get; set; } = 0;
        public string? RoleName { get; set; } = string.Empty;
    }
}