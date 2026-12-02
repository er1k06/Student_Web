namespace StudentWeb.ViewModels.Event
{
    public class EventDetailsViewModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public string Description { get; set; } = null!;

        public DateTime StartDate { get; set; }

        public string Location { get; set; } = null!;

        public string? ImageUrl { get; set; }
    }
}