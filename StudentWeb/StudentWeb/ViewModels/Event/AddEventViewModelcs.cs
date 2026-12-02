using System.ComponentModel.DataAnnotations;

namespace StudentWeb.ViewModels.Event
{
    public class CreateEventViewModel
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        [Required]
        [MaxLength(1000)]
        public string Description { get; set; } = null!;

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        [MaxLength(200)]
        public string Location { get; set; } = null!;

        [MaxLength(500)]
        public string? ImageUrl { get; set; }
    }
}