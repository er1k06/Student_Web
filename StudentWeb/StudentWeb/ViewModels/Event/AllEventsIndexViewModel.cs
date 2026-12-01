namespace StudentWeb.ViewModels.Event
{
    public class AllEventsIndexViewModel
    {
        public string Id { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public string Location { get; set; } = null!;
        public string? ImageUrl { get; set; }
    }
}
