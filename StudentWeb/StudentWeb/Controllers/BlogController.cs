using Microsoft.AspNetCore.Mvc;

namespace StudentWeb.Controllers
{
    public class BlogController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
