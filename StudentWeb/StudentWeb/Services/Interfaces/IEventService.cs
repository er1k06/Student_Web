namespace StudentWeb.Services.Interfaces
{
    using StudentWeb.ViewModels.Event;

    public interface IEventService
    {
        Task<IEnumerable<AllEventsIndexViewModel>> GetAllEventsAsync();
        Task AddEventAsync(CreateEventViewModel model);
        Task<EventDetailsViewModel?> GetEventDetailsAsync(Guid id);

        Task<EditEventViewModel?> GetEventForEditAsync(Guid id);

        Task EditEventAsync(EditEventViewModel model);

        Task DeleteEventAsync(Guid id);
    }
}