using Microsoft.AspNetCore.Mvc;

namespace StudentWeb.Controllers
{
    public class EventController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
    }
}
