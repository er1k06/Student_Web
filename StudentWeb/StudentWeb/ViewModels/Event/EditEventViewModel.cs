using System.ComponentModel.DataAnnotations;
using StudentWeb.Constants;

namespace StudentWeb.ViewModels.Event
{
    public class EditEventViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = ErrorMessages.EventNameRequired)]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = ErrorMessages.EventDescriptionRequired)]
        public string Description { get; set; } = null!;

        [Required(ErrorMessage = ErrorMessages.EventDateRequired)]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = ErrorMessages.EventLocationRequired)]
        public string Location { get; set; } = null!;

        public string? ImageUrl { get; set; }
        public IFormFile? ImageFile { get; set; }
    }
}