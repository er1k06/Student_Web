namespace StudentWeb.Services.Interfaces
{
    using StudentWeb.ViewModels.Event;

    public interface IEventService
    {
        Task<EventsPageViewModel> GetAllEventsAsync(int page, int pageSize);
        Task AddEventAsync(CreateEventViewModel model);
        Task<EventDetailsViewModel?> GetEventDetailsAsync(Guid id);

        Task<EditEventViewModel?> GetEventForEditAsync(Guid id);

        Task EditEventAsync(EditEventViewModel model);

        Task DeleteEventAsync(Guid id);
    }
}