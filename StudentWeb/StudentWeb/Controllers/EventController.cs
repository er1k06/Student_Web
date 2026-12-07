
namespace StudentWeb.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using StudentWeb.Services.Interfaces;
    using StudentWeb.ViewModels.Event;

    public class EventController : BaseController
    {
        private readonly IEventService eventService;

        public EventController(IEventService eventService)
        {
            this.eventService = eventService;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Index(int page = 1)
        {
            const int pageSize = 6;

            var response = await eventService.GetAllEventsAsync(page, pageSize);

            var error = HandleServiceResponse(response);

            if (error != null)
            {
                return error;
            }

            return View(response.Data);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(CreateEventViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var response = await eventService.AddEventAsync(model);

            var error = HandleServiceResponse(response);

            if (error != null)
            {
                return error;
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            TempData["SuccessMessage"] = "Event added successfully!";

            return RedirectToAction(nameof(Index));
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Details(Guid id)
        {
            var response = await eventService.GetEventDetailsAsync(id);

            var error = HandleServiceResponse(response);

            if (error != null)
            {
                return error;
            }

            return View(response.Data);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var response = await eventService.GetEventForEditAsync(id);

            var error = HandleServiceResponse(response);

            if (error != null)
            {
                return error;
            }

            return View(response.Data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditEventViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var response = await eventService.EditEventAsync(model);

            var error = HandleServiceResponse(response);

            if (error != null)
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                return error;
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            TempData["SuccessMessage"] = "Event updated successfully!";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            var response = await eventService.DeleteEventAsync(id);

            var error = HandleServiceResponse(response);

            if (error != null)
            {
                return error;
            }

            TempData["SuccessMessage"] = "Event deleted successfully!";

            return RedirectToAction(nameof(Index));
        }
    }
}
