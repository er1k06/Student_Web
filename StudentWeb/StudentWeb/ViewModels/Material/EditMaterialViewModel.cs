namespace StudentWeb.ViewModels.Material
{
    using Microsoft.AspNetCore.Http;
    using StudentWeb.Constants;
    using System.ComponentModel.DataAnnotations;

    public class EditMaterialViewModel
    {
        [Required]
        public Guid Id { get; set; }

        [Required(ErrorMessage = ErrorMessages.MaterialTitleRequired)]
        [MaxLength(100, ErrorMessage = ErrorMessages.MaterialTitleTooLong)]
        [MinLength(5, ErrorMessage = ErrorMessages.MaterialTitleTooShort)]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = ErrorMessages.MaterialDescriptionRequired)]
        [MaxLength(500, ErrorMessage = ErrorMessages.MaterialDescriptionTooLong)]
        [MinLength(10, ErrorMessage = ErrorMessages.MaterialDescriptionTooShort)]
        public string Description { get; set; } = null!;

        [Required(ErrorMessage = ErrorMessages.MaterialCategoryRequired)]
        [MaxLength(50, ErrorMessage = ErrorMessages.MaterialCategoryTooLong)]
        [MinLength(3, ErrorMessage = ErrorMessages.MaterialCategoryTooShort)]
        public string Category { get; set; } = null!;

        public IFormFile? File { get; set; }
    }
}