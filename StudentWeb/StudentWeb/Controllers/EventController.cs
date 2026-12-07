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

            var model = await eventService.GetAllEventsAsync(page, pageSize);

            return View(model);
        }
        [HttpGet]
       public async Task<IActionResult>Add()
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

            await eventService.AddEventAsync(model);

            return RedirectToAction(nameof(Index));
        }
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Details(Guid id)
        {
            var eventModel = await eventService.GetEventDetailsAsync(id);

            if (eventModel == null)
            {
                return NotFound();
            }

            return View(eventModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var eventModel = await eventService.GetEventForEditAsync(id);

            if (eventModel == null)
            {
                return NotFound();
            }

            return View(eventModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditEventViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await eventService.EditEventAsync(model);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            await eventService.DeleteEventAsync(id);

            return RedirectToAction(nameof(Index));
        }
    }
}