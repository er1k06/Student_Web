
namespace StudentWeb.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.Security.Claims;
    using StudentWeb.Services.Interfaces;
    using StudentWeb.ViewModels.Task;
    public class TasksController : BaseController
    {
        private readonly ITaskService taskService;

        public TasksController(ITaskService taskService)
        {
            this.taskService = taskService;
        }

        // GET: Task
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = GetUserId();

            if (userId == null)
            {
                return Challenge();
            }

            var tasks = await taskService.GetAllTasksAsync(userId.Value);

            return View(tasks);
        }

        // POST: Task/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTaskViewModel model)
        {
            var userId = GetUserId();

            if (userId == null)
            {
                return Challenge();
            }

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please enter a valid task title.";
                return RedirectToAction(nameof(Index));
            }

            await taskService.AddTaskAsync(model, userId.Value);

            TempData["SuccessMessage"] = "Task added successfully!";

            return RedirectToAction(nameof(Index));
        }

        // GET: Task/Edit/{id}
        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var userId = GetUserId();

            if (userId == null)
            {
                return Challenge();
            }

            var tasks = await taskService.GetAllTasksAsync(userId.Value);

            var task = tasks.FirstOrDefault(t => t.Id == id);

            if (task == null)
            {
                return NotFound();
            }

            var model = new EditTaskViewModel
            {
                Id = task.Id,
                Title = task.Title,
                IsDone = task.IsDone,
                InProgress = task.InProgress
            };

            return View(model);
        }

        // POST: Task/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditTaskViewModel model)
        {
            var userId = GetUserId();

            if (userId == null)
            {
                return Challenge();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await taskService.EditTaskAsync(model, userId.Value);

            TempData["SuccessMessage"] = "Task updated successfully!";

            return RedirectToAction(nameof(Index));
        }

        // POST: Task/Delete/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            var userId = GetUserId();

            if (userId == null)
            {
                return Challenge();
            }

            await taskService.DeleteTaskAsync(id, userId.Value);

            TempData["SuccessMessage"] = "Task deleted successfully!";

            return RedirectToAction(nameof(Index));
        }

        // POST: Task/ChangeStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(
            Guid id,
            bool isDone,
            bool inProgress)
        {
            var userId = GetUserId();

            if (userId == null)
            {
                return Challenge();
            }

            await taskService.ChangeTaskStatusAsync(
                id,
                userId.Value,
                isDone,
                inProgress
            );

            return RedirectToAction(nameof(Index));
        }

        private Guid? GetUserId()
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (Guid.TryParse(userIdValue, out var userId))
            {
                return userId;
            }

            return null;
        }
    }
}
