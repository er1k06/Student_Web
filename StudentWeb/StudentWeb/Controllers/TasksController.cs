
namespace StudentWeb.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using StudentWeb.Services.Interfaces;
    using StudentWeb.ViewModels.Task;

    public class TasksController : BaseController
    {
        private readonly ITaskService taskService;

        public TasksController(ITaskService taskService)
        {
            this.taskService = taskService;
        }

        // GET: Tasks
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            if (!Guid.TryParse(GetUserId, out var userId))
            {
                return Challenge();
            }

            var response = await taskService.GetAllTasksAsync(userId);

            var error = HandleServiceResponse(response);

            if (error != null)
            {
                return error;
            }

            return View(response.Data);
        }

        // POST: Tasks/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTaskViewModel model)
        {
            if (!Guid.TryParse(GetUserId, out var userId))
            {
                return Challenge();
            }

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] =
                    "Please enter a valid task title.";

                return RedirectToAction(nameof(Index));
            }

            var response = await taskService.AddTaskAsync(model, userId);

            var error = HandleServiceResponse(response);

            if (error != null)
            {
                return error;
            }

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] =
                    string.Join(" ", ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage));

                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Task added successfully!";

            return RedirectToAction(nameof(Index));
        }

        // GET: Tasks/Edit/{id}
        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            if (!Guid.TryParse(GetUserId, out var userId))
            {
                return Challenge();
            }

            var response = await taskService.GetAllTasksAsync(userId);

            var error = HandleServiceResponse(response);

            if (error != null)
            {
                return error;
            }

            var task = response.Data?.FirstOrDefault(t => t.Id == id);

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

        // POST: Tasks/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditTaskViewModel model)
        {
            if (!Guid.TryParse(GetUserId, out var userId))
            {
                return Challenge();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var response = await taskService.EditTaskAsync(model, userId);

            var error = HandleServiceResponse(response);

            if (error != null)
            {
                return error;
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            TempData["SuccessMessage"] = "Task updated successfully!";

            return RedirectToAction(nameof(Index));
        }

        // POST: Tasks/Delete/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            if (!Guid.TryParse(GetUserId, out var userId))
            {
                return Challenge();
            }

            var response = await taskService.DeleteTaskAsync(id, userId);

            var error = HandleServiceResponse(response);

            if (error != null)
            {
                return error;
            }

            TempData["SuccessMessage"] = "Task deleted successfully!";

            return RedirectToAction(nameof(Index));
        }

        // POST: Tasks/ChangeStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(
            Guid id,
            bool isDone,
            bool inProgress)
        {
            if (!Guid.TryParse(GetUserId, out var userId))
            {
                return Challenge();
            }

            var response = await taskService.ChangeTaskStatusAsync(
                id,
                userId,
                isDone,
                inProgress);

            var error = HandleServiceResponse(response);

            if (error != null)
            {
                return error;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
