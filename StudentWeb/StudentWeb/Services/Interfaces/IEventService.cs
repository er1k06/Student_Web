namespace StudentWeb.Services.Interfaces
{
    using StudentWeb.Data.Response;
    using StudentWeb.ViewModels.Event;

    public interface IEventService
    {
        Task<ServiceResponse<EventsPageViewModel>> GetAllEventsAsync(
            int page,
            int pageSize);

        Task<ServiceResponse> AddEventAsync(CreateEventViewModel model);

        Task<ServiceResponse<EventDetailsViewModel>> GetEventDetailsAsync(
            Guid id);

        Task<ServiceResponse<EditEventViewModel>> GetEventForEditAsync(
            Guid id);

        Task<ServiceResponse> EditEventAsync(EditEventViewModel model);

        Task<ServiceResponse> DeleteEventAsync(Guid id);
    }
}
