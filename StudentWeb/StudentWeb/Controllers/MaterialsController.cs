using Microsoft.AspNetCore.Mvc;

namespace StudentWeb.Controllers
{
    public class MaterialsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
