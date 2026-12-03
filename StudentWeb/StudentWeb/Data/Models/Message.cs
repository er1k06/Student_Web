namespace StudentWeb.Models
{
    using StudentWeb.Data.Models;
    public class Message
    {
        public Guid Id { get; set; }

        public string MessageText { get; set; } = null!;

        public DateTime SentOn { get; set; }

        public Guid SenderId { get; set; }

        public ApplicationUser Sender { get; set; } = null!;
    }
}