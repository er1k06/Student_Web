using Microsoft.AspNetCore.Mvc;

namespace StudentWeb.Controllers
{
    public class MaterialsController : BaseController
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
