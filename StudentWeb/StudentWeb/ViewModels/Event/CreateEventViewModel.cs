namespace StudentWeb.ViewModels.Event
{
    using StudentWeb.Constants;
    using System.ComponentModel.DataAnnotations;
    using Microsoft.AspNetCore.Http;
    public class CreateEventViewModel
    {
        [Required(ErrorMessage = ErrorMessages.EventNameRequired)]
        [MaxLength(100,ErrorMessage =ErrorMessages.EventNameMaxLength)]
        [MinLength(5,ErrorMessage = ErrorMessages.EventNameMinLength)]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = ErrorMessages.EventDescriptionRequired)]
        [MaxLength(500,ErrorMessage =ErrorMessages.EventDescriptionMaxLength)]
        [MinLength(10,ErrorMessage = ErrorMessages.EventDescriptionMinLength)]
        public string Description { get; set; } = null!;

        [Required(ErrorMessage = ErrorMessages.EventDateRequired)]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = ErrorMessages.EventLocationRequired)]
        [MaxLength(200,ErrorMessage =ErrorMessages.EventLocationMaxLength)]
        [MinLength(5,ErrorMessage = ErrorMessages.EventLocationMinLength)]
        public string Location { get; set; } = null!;

        public IFormFile? ImageFile { get; set; }
    }
}