namespace StudentWeb.Services.Interfaces
{
    using StudentWeb.ViewModels.Event;

    public interface IEventService
    {
        Task<IEnumerable<AllEventsIndexViewModel>> GetAllEventsAsync();
        Task AddEventAsync(CreateEventViewModel model);
    }
}