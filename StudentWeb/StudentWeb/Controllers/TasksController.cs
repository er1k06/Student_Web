using Microsoft.AspNetCore.Mvc;

namespace StudentWeb.Controllers
{
    public class TasksController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
