namespace StudentWeb.Data.Models
{ 
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using static StudentWeb.Data.Common.EntityValiddation.Event;
    public class Event
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(NameMaxLength)]
        public string Name { get; set; } = null!;

        [Required]
        [MaxLength(DescriptionMaxLength)]
        public string Description { get; set; } = null!;

        [Required]
        [Column(TypeName = StartDateColumnType)]
        public DateTime StartDate { get; set; }

        [Required]
        [MaxLength(LocationMaxLength)]
        public  string Location { get; set; } = null!;

        [MaxLength(ImageUrlMaxLength)]
        public string? ImageUrl { get; set; }
        public bool IsDeleted { get; set; }
    }
}
