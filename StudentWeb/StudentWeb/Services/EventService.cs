using Microsoft.EntityFrameworkCore;
using StudentWeb.Data;
using StudentWeb.Services.Interfaces;
using StudentWeb.ViewModels.Event;

namespace StudentWeb.Services
{
    public class EventService : IEventService
    {
        private readonly StudentWebDbContext context;

        public EventService(StudentWebDbContext context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<AllEventsIndexViewModel>> GetAllEventsAsync()
        {
            var events = await context.Events
                .Where(e => !e.IsDeleted)
                .OrderBy(e => e.StartDate)
                .Select(static e => new AllEventsIndexViewModel
                {
                    Id = e.Id.ToString(), // Fix: Convert Guid to string
                    Name = e.Name,
                    Description = e.Description,
                    StartDate = e.StartDate,
                    Location = e.Location,
                    ImageUrl = e.ImageUrl
                })
                .ToListAsync();

            return events;
        }
    }
}