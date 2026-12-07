namespace StudentWeb.ViewModels.Material
{
    using StudentWeb.Constants;
    using System.ComponentModel.DataAnnotations;

    public class CreateMaterialViewModel
    {
        [Required(ErrorMessage = ErrorMessages.MaterialTitleRequired)]
        [MaxLength(100, ErrorMessage = ErrorMessages.MaterialTitleTooLong)]
        [MinLength(5, ErrorMessage = ErrorMessages.MaterialTitleTooShort)]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = ErrorMessages.MaterialDescriptionRequired)]
        [MaxLength(500, ErrorMessage = ErrorMessages.MaterialDescriptionTooLong)]
        [MinLength(10, ErrorMessage = ErrorMessages.MaterialDescriptionTooShort)]
        public string Description { get; set; } = null!;

        [Required(ErrorMessage = ErrorMessages.MaterialCategoryRequired)]
        [MaxLength(50, ErrorMessage =ErrorMessages.MaterialCategoryTooLong)]
        [MinLength(3, ErrorMessage = ErrorMessages.MaterialCategoryTooShort)]
        public string Category { get; set; } = null!;

        [Required(ErrorMessage = ErrorMessages.MaterialFileRequired)]
        public IFormFile File { get; set; } = null!;
    }
}