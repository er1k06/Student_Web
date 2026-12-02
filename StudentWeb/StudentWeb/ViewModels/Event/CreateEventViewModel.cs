using StudentWeb.Constants;
using System.ComponentModel.DataAnnotations;

namespace StudentWeb.ViewModels.Event
{
    public class CreateEventViewModel
    {
        [Required(ErrorMessage = ErrorMessages.EventNameRequired)]
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = ErrorMessages.EventDescriptionRequired)]
        [MaxLength(1000)]
        public string Description { get; set; } = null!;

        [Required(ErrorMessage = ErrorMessages.EventDateRequired)]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = ErrorMessages.EventLocationRequired)]
        [MaxLength(200)]
        public string Location { get; set; } = null!;

        [MaxLength(500)]
        public string? ImageUrl { get; set; }
    }
}