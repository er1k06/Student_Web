
namespace StudentWeb.Services
{
    using Microsoft.EntityFrameworkCore;
    using StudentWeb.Data;
    using StudentWeb.Data.Enums;
    using StudentWeb.Data.Models;
    using StudentWeb.Data.Response;
    using StudentWeb.Services.Interfaces;
    using StudentWeb.ViewModels.Task;

    public class TaskService : ITaskService
    {
        private readonly StudentWebDbContext context;

        public TaskService(StudentWebDbContext context)
        {
            this.context = context;
        }

        public async Task<ServiceResponse<IEnumerable<TaskViewModel>>> GetAllTasksAsync(Guid userId)
        {
            var tasks = await context.ToDoTasks
                .Where(t => t.UserId == userId && !t.IsDeleted)
                .Select(t => new TaskViewModel
                {
                    Id = t.Id,
                    Title = t.Title,
                    IsDone = t.IsDone,
                    InProgress = t.InProgress
                })
                .ToListAsync();

            return new ServiceResponse<IEnumerable<TaskViewModel>>
            {
                Status = ServiceResponseStatus.Success,
                Data = tasks
            };
        }

        public async Task<ServiceResponse> AddTaskAsync(
            CreateTaskViewModel model,
            Guid userId)
        {
            if (string.IsNullOrWhiteSpace(model.Title))
            {
                return new ServiceResponse
                {
                    Status = ServiceResponseStatus.ValidationError,
                    ErrorMessages = new List<string>
                    {
                        "Task title cannot be empty."
                    }
                };
            }

            var task = new ToDoTask
            {
                Id = Guid.NewGuid(),
                Title = model.Title.Trim(),
                IsDone = false,
                InProgress = false,
                IsDeleted = false,
                UserId = userId
            };

            await context.ToDoTasks.AddAsync(task);
            await context.SaveChangesAsync();

            return new ServiceResponse
            {
                Status = ServiceResponseStatus.Success
            };
        }

        public async Task<ServiceResponse> EditTaskAsync(
            EditTaskViewModel model,
            Guid userId)
        {
            if (string.IsNullOrWhiteSpace(model.Title))
            {
                return new ServiceResponse
                {
                    Status = ServiceResponseStatus.ValidationError,
                    ErrorMessages = new List<string>
                    {
                        "Task title cannot be empty."
                    }
                };
            }

            var task = await context.ToDoTasks
                .FirstOrDefaultAsync(t =>
                    t.Id == model.Id &&
                    t.UserId == userId &&
                    !t.IsDeleted);

            if (task == null)
            {
                return new ServiceResponse
                {
                    Status = ServiceResponseStatus.NotFound,
                    ErrorMessages = new List<string>
                    {
                        "Task not found."
                    }
                };
            }

            task.Title = model.Title.Trim();
            task.IsDone = model.IsDone;
            task.InProgress = model.InProgress;

            await context.SaveChangesAsync();

            return new ServiceResponse
            {
                Status = ServiceResponseStatus.Success
            };
        }

        public async Task<ServiceResponse> DeleteTaskAsync(
            Guid id,
            Guid userId)
        {
            var task = await context.ToDoTasks
                .FirstOrDefaultAsync(t =>
                    t.Id == id &&
                    t.UserId == userId &&
                    !t.IsDeleted);

            if (task == null)
            {
                return new ServiceResponse
                {
                    Status = ServiceResponseStatus.NotFound,
                    ErrorMessages = new List<string>
                    {
                        "Task not found."
                    }
                };
            }

            task.IsDeleted = true;

            await context.SaveChangesAsync();

            return new ServiceResponse
            {
                Status = ServiceResponseStatus.Success
            };
        }

        public async Task<ServiceResponse> ChangeTaskStatusAsync(
            Guid id,
            Guid userId,
            bool isDone,
            bool inProgress)
        {
            if (isDone && inProgress)
            {
                return new ServiceResponse
                {
                    Status = ServiceResponseStatus.ValidationError,
                    ErrorMessages = new List<string>
                    {
                        "A task cannot be completed and in progress at the same time."
                    }
                };
            }

            var task = await context.ToDoTasks
                .FirstOrDefaultAsync(t =>
                    t.Id == id &&
                    t.UserId == userId &&
                    !t.IsDeleted);

            if (task == null)
            {
                return new ServiceResponse
                {
                    Status = ServiceResponseStatus.NotFound,
                    ErrorMessages = new List<string>
                    {
                        "Task not found."
                    }
                };
            }

            task.IsDone = isDone;
            task.InProgress = inProgress;

            await context.SaveChangesAsync();

            return new ServiceResponse
            {
                Status = ServiceResponseStatus.Success
            };
        }
    }
}
