namespace StudentWeb.Services.Interfaces
{
    using StudentWeb.ViewModels.Task;
    public interface ITaskService
    {
        Task<IEnumerable<TaskViewModel>> GetAllTasksAsync(Guid userId);
        Task AddTaskAsync(CreateTaskViewModel model, Guid userId);
        Task EditTaskAsync(EditTaskViewModel model, Guid userId);
        Task DeleteTaskAsync(Guid id,Guid userId);
        Task ChangeTaskStatusAsync(Guid id, Guid userId,bool isDone,bool inProgress);
    }
}
