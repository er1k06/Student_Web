namespace StudentWeb.Services.Interfaces
{
    using StudentWeb.ViewModels.Blog;
    public interface IMessageService
    {
        Task<ChatViewModel> GetMessagesAsync();

        Task SendMessageAsync(string messageText);
    }
}