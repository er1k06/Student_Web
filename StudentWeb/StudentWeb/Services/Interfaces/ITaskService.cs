
namespace StudentWeb.Services.Interfaces
{
    using StudentWeb.Data.Response;
    using StudentWeb.ViewModels.Task;

    public interface ITaskService
    {
        Task<ServiceResponse<IEnumerable<TaskViewModel>>> GetAllTasksAsync(Guid userId);

        Task<ServiceResponse> AddTaskAsync(CreateTaskViewModel model, Guid userId);

        Task<ServiceResponse> EditTaskAsync(EditTaskViewModel model, Guid userId);

        Task<ServiceResponse> DeleteTaskAsync(Guid id, Guid userId);

        Task<ServiceResponse> ChangeTaskStatusAsync(
            Guid id,
            Guid userId,
            bool isDone,
            bool inProgress);
    }
}
