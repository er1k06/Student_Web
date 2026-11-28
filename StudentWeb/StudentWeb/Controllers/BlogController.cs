using Microsoft.AspNetCore.Mvc;

namespace StudentWeb.Controllers
{
    public class BlogController : BaseController
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
