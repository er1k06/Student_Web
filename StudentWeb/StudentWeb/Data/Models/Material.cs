namespace StudentWeb.Models
{
    using StudentWeb.Data.Models;
    using System.ComponentModel.DataAnnotations;
    using static StudentWeb.Data.Common.EntityValiddation.Material;

    public class Material
    {
        public Guid Id { get; set; }

        [Required]
        [MaxLength(TitleMaxLength)]
        public string Title { get; set; } = null!;

        [Required]
        [MaxLength(DescriptionMaxLength)]
        public string Description { get; set; } = null!;

        [Required]
        public string FileName { get; set; } = null!;

        [Required]
        public string FilePath { get; set; } = null!;

        [Required]
        [MaxLength(CategoryMaxLength)]
        public string Category { get; set; } = null!;

        public DateTime UploadedOn { get; set; }

        public Guid UploaderId { get; set; }

        public ApplicationUser Uploader { get; set; } = null!;
    }
}
