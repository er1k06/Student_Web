namespace StudentWeb.ViewModels.Task
{
    using StudentWeb.Constants;
    using System.ComponentModel.DataAnnotations;
    public class EditTaskViewModel
    {
        public Guid Id { get; set; }
        [Required(ErrorMessage = ErrorMessages.TaskTitleRequired)]
        [MaxLength(100, ErrorMessage = ErrorMessages.TaskTitleMaxLength)]
        [MinLength(5, ErrorMessage = ErrorMessages.TaskTitleMinLength)]
        public string Title { get; set; } = null!;
        public bool IsDone { get; set; }
        public bool InProgress { get; set; }
    }
}
