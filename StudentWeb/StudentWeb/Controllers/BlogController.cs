namespace StudentWeb.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using StudentWeb.Services.Interfaces;

    [Authorize]
    public class BlogController : BaseController
    {
        private readonly IMessageService messageService;

        public BlogController(IMessageService messageService)
        {
            this.messageService = messageService;
        }

        public async Task<IActionResult> Index()
        {
            var model = await messageService.GetMessagesAsync();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Send(string messageText)
        {
            if (string.IsNullOrWhiteSpace(messageText))
            {
                return RedirectToAction(nameof(Index));
            }

            await messageService.SendMessageAsync(messageText);

            return RedirectToAction(nameof(Index));
        }
    }
}