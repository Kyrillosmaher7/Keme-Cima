using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EyeScenceApp.Domain.Entities
{
    public class Genre
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        [MaxLength(255)]
        [MinLength(3)]
        [Display(Name = "Category Name ")]
        public string NameAr { get; set; } = string.Empty;
        public string? Url { get; set; }
        public int? TMDBGenreId { get; set; }
        public string? source { get; set; }
        public ICollection<DigitalContentGenres> contents { get; set; } =  new List<DigitalContentGenres>();

        
    }
}
