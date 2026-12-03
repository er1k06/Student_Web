namespace StudentWeb.ViewModels.Material
{
    using System.ComponentModel.DataAnnotations;
    using Microsoft.AspNetCore.Http;

    public class EditMaterialViewModel
    {
        [Required]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(100)]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(500)]
        public string Description { get; set; } = null!;

        [Required(ErrorMessage = "Please select a category.")]
        public string Category { get; set; } = null!;

        public IFormFile? File { get; set; }
    }
}