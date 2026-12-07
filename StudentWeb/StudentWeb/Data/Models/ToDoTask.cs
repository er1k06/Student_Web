
namespace StudentWeb.Data.Models
{
    using System.ComponentModel.DataAnnotations;
    using static StudentWeb.Data.Common.EntityValiddation.Task;

    public class ToDoTask
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(TitleMaxLength)]
        public string Title { get; set; } = null!;

        public bool IsDone { get; set; } = false;

        public bool InProgress { get; set; } = false;

        public bool IsDeleted { get; set; } = false;

        public Guid UserId { get; set; }

        public ApplicationUser User { get; set; } = null!;
    }
}
