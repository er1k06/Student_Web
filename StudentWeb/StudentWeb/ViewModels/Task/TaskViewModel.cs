namespace StudentWeb.ViewModels.Task
{
    public class TaskViewModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public bool IsDone { get; set; }
        public bool InProgress { get; set; }
    }
}
