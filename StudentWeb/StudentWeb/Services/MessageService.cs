namespace StudentWeb.Services
{
    using Microsoft.EntityFrameworkCore;
    using StudentWeb.Data;
    using StudentWeb.Models;
    using StudentWeb.Services.Interfaces;
    using StudentWeb.ViewModels.Blog;
    using System.Security.Claims;

    public class MessageService : IMessageService
    {
        private readonly StudentWebDbContext context;
        private readonly IHttpContextAccessor httpContextAccessor;

        public MessageService(
            StudentWebDbContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            this.context = context;
            this.httpContextAccessor = httpContextAccessor;
        }

        public async Task<ChatViewModel> GetMessagesAsync()
        {
            var messages = await context.Messages
                .Include(m => m.Sender)
                .OrderBy(m => m.SentOn)
                .Select(m => new MessageViewModel
                {
                    MessageText = m.MessageText,
                    SenderName = m.Sender.UserName!
                })
                .ToListAsync();

            return new ChatViewModel
            {
                Messages = messages
            };
        }

        public async Task SendMessageAsync(string messageText)
        {
            var userId = httpContextAccessor.HttpContext?
                .User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                throw new UnauthorizedAccessException();
            }

            var message = new Message
            {
                Id = Guid.NewGuid(),
                MessageText = messageText,
                SentOn = DateTime.UtcNow,
                SenderId = Guid.Parse(userId)
            };

            await context.Messages.AddAsync(message);
            await context.SaveChangesAsync();
        }
    }
}