
namespace StudentWeb.Services
{
    using Microsoft.EntityFrameworkCore;
    using StudentWeb.Data;
    using StudentWeb.Data.Models;
    using StudentWeb.Services.Interfaces;
    using StudentWeb.ViewModels.Task;

    public class TaskService : ITaskService
    {
        private readonly StudentWebDbContext context;

        public TaskService(StudentWebDbContext context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<TaskViewModel>> GetAllTasksAsync(Guid userId)
        {
            return await context.ToDoTasks
                .Where(t => t.UserId == userId && !t.IsDeleted)
                .Select(t => new TaskViewModel
                {
                    Id = t.Id,
                    Title = t.Title,
                    IsDone = t.IsDone,
                    InProgress = t.InProgress
                })
                .ToListAsync();
        }
        public async Task AddTaskAsync(CreateTaskViewModel model, Guid userId)
        {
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
        }

        public async Task EditTaskAsync(EditTaskViewModel model, Guid userId)
        {
            var task = await context.ToDoTasks
                .FirstOrDefaultAsync(t =>
                    t.Id == model.Id &&
                    t.UserId == userId &&
                    !t.IsDeleted);

            if (task == null)
            {
                throw new InvalidOperationException("Task not found.");
            }

            task.Title = model.Title.Trim();
            task.IsDone = model.IsDone;
            task.InProgress = model.InProgress;

            await context.SaveChangesAsync();
        }

        public async Task DeleteTaskAsync(Guid id, Guid userId)
        {
            var task = await context.ToDoTasks
                .FirstOrDefaultAsync(t =>
                    t.Id == id &&
                    t.UserId == userId &&
                    !t.IsDeleted);

            if (task == null)
            {
                throw new InvalidOperationException("Task not found.");
            }

            task.IsDeleted = true;

            await context.SaveChangesAsync();
        }

        public async Task ChangeTaskStatusAsync(
            Guid id,
            Guid userId,
            bool isDone,
            bool inProgress)
        {
            if (isDone && inProgress)
            {
                throw new ArgumentException(
                    "A task cannot be completed and in progress at the same time.");
            }

            var task = await context.ToDoTasks
                .FirstOrDefaultAsync(t =>
                    t.Id == id &&
                    t.UserId == userId &&
                    !t.IsDeleted);

            if (task == null)
            {
                throw new InvalidOperationException("Task not found.");
            }

            task.IsDone = isDone;
            task.InProgress = inProgress;

            await context.SaveChangesAsync();
        }
    }
}
