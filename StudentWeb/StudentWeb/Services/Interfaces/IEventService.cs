using StudentWeb.ViewModels.Event;

namespace StudentWeb.Services.Interfaces
{
    public interface IEventService
    {
        Task<IEnumerable<AllEventsIndexViewModel>> GetAllEventsAsync();
    }
}