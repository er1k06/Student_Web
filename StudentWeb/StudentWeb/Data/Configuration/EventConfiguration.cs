namespace StudentWeb.Data.Configuration
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using StudentWeb.Data.Models;
    public class EventConfiguration:IEntityTypeConfiguration<Event>
    {
        public static readonly IEnumerable<Event>EventSeedData = new List<Event>()
        {
            new Event
            {
                Id = Guid.Parse("a1111111-1111-1111-1111-111111111111"),
                Name = "Tech Conference 2027",
                Description = "Conference dedicated to modern technologies, software development and innovation.",
                StartDate = new DateTime(2027, 3, 15, 10, 0, 0),
                Location = "Plovdiv, Bulgaria",
                ImageUrl = "/images/events/tech-conference.jpg",
                
            },
            new Event
            {
                Id = Guid.Parse("a2222222-2222-2222-2222-222222222222"),
                Name = "Web Development Workshop",
                Description = "A practical workshop covering HTML, CSS, JavaScript and ASP.NET Core.",
                StartDate = new DateTime(2027, 4, 10, 11, 0, 0),
                Location = "Sofia, Bulgaria",
                ImageUrl = "/images/events/web-workshop.jpg",
               
            },
            new Event
            {
                Id = Guid.Parse("a3333333-3333-3333-3333-333333333333"),
                Name = "Student Programming Contest",
                Description = "A programming competition where students can demonstrate their coding and problem-solving skills.",
                StartDate = new DateTime(2027, 5, 5, 9, 0, 0),
                Location = "Plovdiv University, Bulgaria",
                ImageUrl = "/images/events/programming-contest.jpg",
                
            },
            new Event
            {
                Id = Guid.Parse("a4444444-4444-4444-4444-444444444444"),
                Name = "AI and Machine Learning Seminar",
                Description = "An introductory seminar about artificial intelligence, machine learning and their real-world applications.",
                StartDate = new DateTime(2027, 6, 12, 14, 0, 0),
                Location = "Varna, Bulgaria",
                ImageUrl = "/images/events/ai-seminar.jpg",
               
            },
            new Event
            {
                Id = Guid.Parse("a5555555-5555-5555-5555-555555555555"),
                Name = "Game Development Meetup",
                Description = "A meetup for game development enthusiasts interested in Unity, C# and modern game design.",
                StartDate = new DateTime(2027, 7, 20, 16, 0, 0),
                Location = "Burgas, Bulgaria",
                ImageUrl = "/images/events/game-development.jpg",
                
            }
        };
        public void Configure(EntityTypeBuilder<Event> builder)
        {
          builder.HasData(EventSeedData);
        }
    }
}
