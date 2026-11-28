using Microsoft.AspNetCore.Mvc;

namespace StudentWeb.Controllers
{
    public class EventController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
