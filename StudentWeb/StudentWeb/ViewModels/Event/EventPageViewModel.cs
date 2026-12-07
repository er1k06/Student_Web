namespace StudentWeb.ViewModels.Event
{
    public class EventsPageViewModel
    {
        public IEnumerable<AllEventsIndexViewModel> Events { get; set; }
            = new List<AllEventsIndexViewModel>();

        public int CurrentPage { get; set; }

        public int TotalPages { get; set; }

        public bool HasPreviousPage => CurrentPage > 1;

        public bool HasNextPage => CurrentPage < TotalPages;
    }
}