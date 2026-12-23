

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EyeScenceApp.Domain.Enums;

namespace EyeScenceApp.Domain.Entities
{
    public class ProductionCompany
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }
        [Required]
        [StringLength(255, MinimumLength = 3)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public Nationality Country { get; set; }
        public Guid? ImageId { get; set; }
        public Image? Image { get; set; }
        public ICollection<DigitalContentProductionCompany> DigitalContents { get; set; } = new List<DigitalContentProductionCompany>();
    }
}