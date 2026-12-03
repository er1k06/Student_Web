namespace StudentWeb.ViewModels.Material
{
    using System.ComponentModel.DataAnnotations;

    public class CreateMaterialViewModel
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(100)]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(500)]
        public string Description { get; set; } = null!;

        [Required(ErrorMessage = "Please select a category.")]
        public string Category { get; set; } = null!;

        [Required(ErrorMessage = "Please select a file.")]
        public IFormFile File { get; set; } = null!;
    }
}