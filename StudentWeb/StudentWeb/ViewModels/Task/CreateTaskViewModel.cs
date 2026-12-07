namespace StudentWeb.ViewModels.Task
{
    using StudentWeb.Constants;
    using System.ComponentModel.DataAnnotations;

    public class CreateTaskViewModel
    {
        [Required(ErrorMessage=ErrorMessages.TaskTitleRequired)]
        [MaxLength(100, ErrorMessage=ErrorMessages.TaskTitleMaxLength)]
        [MinLength(5, ErrorMessage=ErrorMessages.TaskTitleMinLength)]
        public string Title { get; set; } = null!;
    }
}
