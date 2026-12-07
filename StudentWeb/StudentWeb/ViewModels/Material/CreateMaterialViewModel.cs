namespace StudentWeb.ViewModels.Material
{
    using StudentWeb.Constants;
    using System.ComponentModel.DataAnnotations;

    public class CreateMaterialViewModel
    {
        [Required(ErrorMessage = ErrorMessages.MaterialTitleRequired)]
        [StringLength(100)]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = ErrorMessages.MaterialDescriptionRequired)]
        [StringLength(500)]
        public string Description { get; set; } = null!;

        [Required(ErrorMessage = ErrorMessages.MaterialCategoryRequired)]
        public string Category { get; set; } = null!;

        [Required(ErrorMessage = ErrorMessages.MaterialFileRequired)]
        public IFormFile File { get; set; } = null!;
    }
}