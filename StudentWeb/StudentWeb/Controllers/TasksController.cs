using Microsoft.AspNetCore.Mvc;

namespace StudentWeb.Controllers
{
    public class TasksController : BaseController
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
