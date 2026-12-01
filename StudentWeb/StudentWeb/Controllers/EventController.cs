using Microsoft.AspNetCore.Mvc;
using StudentWeb.Services.Interfaces;

namespace StudentWeb.Controllers
{
    public class EventController : BaseController
    {
        private readonly IEventService eventService;

        public EventController(IEventService eventService)
        {
            this.eventService = eventService;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var events = await eventService.GetAllEventsAsync();

            return View(events);
        }
    }
}