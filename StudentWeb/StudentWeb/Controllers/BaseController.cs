using Microsoft.AspNetCore.Mvc;

namespace StudentWeb.Controllers
{
    public class BaseController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
