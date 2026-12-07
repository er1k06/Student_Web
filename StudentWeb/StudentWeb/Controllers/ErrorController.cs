
namespace StudentWeb.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [AllowAnonymous]
    [Route("Error")]
    public class ErrorController : Controller
    {
        [Route("404")]
        public IActionResult NotFoundPage()
        {
            Response.StatusCode = 404;
            return View();
        }

        [Route("500")]
        public IActionResult ServerError()
        {
            Response.StatusCode = 500;
            return View();
        }
    }
}
