using System.ComponentModel.DataAnnotations;
using EyeScenceApp.Domain.Enums;

namespace EyeScenceApp.Domain.Entities
{
    public class Celebrity
    {
     
        public Guid Id { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(100)]
        public string? MiddleName { get; set; } = string.Empty;


        [StringLength(100, MinimumLength = 2)]
        public string? LastName { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Biography { get; set; } = string.Empty;

  
        [DataType(DataType.Date)]
        public DateTime? BirthDate { get; set; }

        public DateTime? DeathDate { get; set; }


        public string? PlaceOfBirth { get; set; }

        [Required]
        public Gender Gender { get; set; }

        public int TotalMovies { get; set; }

        public int TMDBPersonId { get; set; }

        public ICollection<CelebirtyAwards> Awards {  get; set; }
        public ICollection<WorksOn> WorksOn { get; set; } = new HashSet<WorksOn>();

    }
}
