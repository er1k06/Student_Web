
namespace StudentWeb.Tests.Services
{
    using Microsoft.EntityFrameworkCore;
    using NUnit.Framework;
    using StudentWeb.Data;
    using StudentWeb.Data.Enums;
    using StudentWeb.Data.Models;
    using StudentWeb.Services;
    using StudentWeb.Services.Interfaces;
    using StudentWeb.ViewModels.Task;

    [TestFixture]
    public class TaskServiceTests
    {
        private StudentWebDbContext context = null!;
        private ITaskService taskService = null!;
        private Guid userId;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<StudentWebDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            context = new StudentWebDbContext(options);
            taskService = new TaskService(context);
            userId = Guid.NewGuid();
        }

        [TearDown]
        public void TearDown()
        {
            context.Dispose();
        }

        private ToDoTask CreateTask(Guid? ownerId = null, bool isDeleted = false)
        {
            return new ToDoTask
            {
                Id = Guid.NewGuid(),
                Title = "Test task",
                UserId = ownerId ?? userId,
                IsDone = false,
                InProgress = false,
                IsDeleted = isDeleted
            };
        }

        [Test]
        public async Task GetAllTasksAsync_ShouldReturnOnlyCurrentUserTasks()
        {
            var ownTask = CreateTask();
            var anotherUserTask = CreateTask(Guid.NewGuid());

            await context.ToDoTasks.AddRangeAsync(ownTask, anotherUserTask);
            await context.SaveChangesAsync();

            var response = await taskService.GetAllTasksAsync(userId);

            Assert.That(response.Status, Is.EqualTo(ServiceResponseStatus.Success));
            Assert.That(response.Data!.Count(), Is.EqualTo(1));
            Assert.That(response.Data!.First().Id, Is.EqualTo(ownTask.Id));
        }

        [Test]
        public async Task GetAllTasksAsync_ShouldIgnoreDeletedTasks()
        {
            var activeTask = CreateTask();
            var deletedTask = CreateTask(isDeleted: true);

            await context.ToDoTasks.AddRangeAsync(activeTask, deletedTask);
            await context.SaveChangesAsync();

            var response = await taskService.GetAllTasksAsync(userId);

            Assert.That(response.Status, Is.EqualTo(ServiceResponseStatus.Success));
            Assert.That(response.Data!.Count(), Is.EqualTo(1));
            Assert.That(response.Data!.First().Id, Is.EqualTo(activeTask.Id));
        }

        [Test]
        public async Task AddTaskAsync_ShouldCreateTaskSuccessfully()
        {
            var model = new CreateTaskViewModel
            {
                Title = "New task"
            };

            var response = await taskService.AddTaskAsync(model, userId);
            var createdTask = await context.ToDoTasks.FirstOrDefaultAsync();

            Assert.That(response.Status, Is.EqualTo(ServiceResponseStatus.Success));
            Assert.That(createdTask, Is.Not.Null);
            Assert.That(createdTask!.Title, Is.EqualTo("New task"));
            Assert.That(createdTask.UserId, Is.EqualTo(userId));
            Assert.That(createdTask.IsDeleted, Is.False);
        }

        [Test]
        public async Task AddTaskAsync_ShouldTrimTaskTitle()
        {
            var model = new CreateTaskViewModel
            {
                Title = "   New task   "
            };

            var response = await taskService.AddTaskAsync(model, userId);
            var createdTask = await context.ToDoTasks.FirstAsync();

            Assert.That(response.Status, Is.EqualTo(ServiceResponseStatus.Success));
            Assert.That(createdTask.Title, Is.EqualTo("New task"));
        }

        [Test]
        public async Task AddTaskAsync_ShouldReturnValidationErrorForEmptyTitle()
        {
            var model = new CreateTaskViewModel
            {
                Title = "   "
            };

            var response = await taskService.AddTaskAsync(model, userId);

            Assert.That(response.Status, Is.EqualTo(ServiceResponseStatus.ValidationError));
            Assert.That(response.ErrorMessages, Is.Not.Empty);
            Assert.That(await context.ToDoTasks.CountAsync(), Is.EqualTo(0));
        }

        [Test]
        public async Task EditTaskAsync_ShouldUpdateTaskSuccessfully()
        {
            var task = CreateTask();

            await context.ToDoTasks.AddAsync(task);
            await context.SaveChangesAsync();

            var model = new EditTaskViewModel
            {
                Id = task.Id,
                Title = "Updated task",
                IsDone = true,
                InProgress = false
            };

            var response = await taskService.EditTaskAsync(model, userId);
            var updatedTask = await context.ToDoTasks.FindAsync(task.Id);

            Assert.That(response.Status, Is.EqualTo(ServiceResponseStatus.Success));
            Assert.That(updatedTask!.Title, Is.EqualTo("Updated task"));
            Assert.That(updatedTask.IsDone, Is.True);
        }

        [Test]
        public async Task EditTaskAsync_ShouldReturnNotFoundForAnotherUsersTask()
        {
            var task = CreateTask(Guid.NewGuid());

            await context.ToDoTasks.AddAsync(task);
            await context.SaveChangesAsync();

            var model = new EditTaskViewModel
            {
                Id = task.Id,
                Title = "Attempted edit"
            };

            var response = await taskService.EditTaskAsync(model, userId);
            var unchangedTask = await context.ToDoTasks.FindAsync(task.Id);

            Assert.That(response.Status, Is.EqualTo(ServiceResponseStatus.NotFound));
            Assert.That(unchangedTask!.Title, Is.EqualTo("Test task"));
        }

        [Test]
        public async Task DeleteTaskAsync_ShouldSoftDeleteTask()
        {
            var task = CreateTask();

            await context.ToDoTasks.AddAsync(task);
            await context.SaveChangesAsync();

            var response = await taskService.DeleteTaskAsync(task.Id, userId);
            var deletedTask = await context.ToDoTasks.FindAsync(task.Id);

            Assert.That(response.Status, Is.EqualTo(ServiceResponseStatus.Success));
            Assert.That(deletedTask, Is.Not.Null);
            Assert.That(deletedTask!.IsDeleted, Is.True);
        }

        [Test]
        public async Task ChangeTaskStatusAsync_ShouldUpdateTaskStatus()
        {
            var task = CreateTask();

            await context.ToDoTasks.AddAsync(task);
            await context.SaveChangesAsync();

            var response = await taskService.ChangeTaskStatusAsync(
                task.Id, userId, true, false);

            var updatedTask = await context.ToDoTasks.FindAsync(task.Id);

            Assert.That(response.Status, Is.EqualTo(ServiceResponseStatus.Success));
            Assert.That(updatedTask!.IsDone, Is.True);
            Assert.That(updatedTask.InProgress, Is.False);
        }

        [Test]
        public async Task ChangeTaskStatusAsync_ShouldReturnValidationErrorWhenBothStatusesAreTrue()
        {
            var task = CreateTask();

            await context.ToDoTasks.AddAsync(task);
            await context.SaveChangesAsync();

            var response = await taskService.ChangeTaskStatusAsync(
                task.Id, userId, true, true);

            var unchangedTask = await context.ToDoTasks.FindAsync(task.Id);

            Assert.That(response.Status, Is.EqualTo(ServiceResponseStatus.ValidationError));
            Assert.That(unchangedTask!.IsDone, Is.False);
            Assert.That(unchangedTask.InProgress, Is.False);
        }
    }
}
