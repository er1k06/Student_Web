
namespace StudentWeb.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using StudentWeb.Data.Enums;
    using StudentWeb.Data.Response;
    using System.Security.Claims;

    [Authorize]
    public abstract class BaseController : Controller
    {
        protected string? GetUserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        protected string? GetUserEmail =>
            User.FindFirstValue(ClaimTypes.Email);

        protected bool IsUserAuthenticated =>
            User.Identity?.IsAuthenticated ?? false;

        protected IActionResult? HandleServiceResponse(
            ServiceResponse response)
        {
            switch (response.Status)
            {
                case ServiceResponseStatus.Success:
                    return null;

                case ServiceResponseStatus.NotFound:
                    return NotFound();

                case ServiceResponseStatus.ValidationError:
                    foreach (var error in response.ErrorMessages)
                    {
                        ModelState.AddModelError(string.Empty, error);
                    }

                    return null;

                case ServiceResponseStatus.Unauthorized:
                    return Forbid();

                case ServiceResponseStatus.GeneralError:
                default:
                    return StatusCode(500);
            }
        }
    }
}
