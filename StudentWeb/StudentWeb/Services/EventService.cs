
namespace StudentWeb.Services
{
    using Microsoft.EntityFrameworkCore;
    using StudentWeb.Data;
    using StudentWeb.Services.Interfaces;
    using StudentWeb.ViewModels.Event;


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
        public async Task AddEventAsync(CreateEventViewModel model)
        {
            var newEvent = new Data.Models.Event
            {
                Id = Guid.NewGuid(),
                Name = model.Name,
                Description = model.Description,
                StartDate = model.StartDate,
                Location = model.Location,
                ImageUrl = model.ImageUrl,
                IsDeleted = false
            };

            await context.Events.AddAsync(newEvent);
            await context.SaveChangesAsync();
        }
        public async Task<EventDetailsViewModel?> GetEventDetailsAsync(Guid id)
        {
            return await context.Events
                .Where(e => e.Id == id && !e.IsDeleted)
                .Select(e => new EventDetailsViewModel
                {
                    Id = e.Id,
                    Name = e.Name,
                    Description = e.Description,
                    StartDate = e.StartDate,
                    Location = e.Location,
                    ImageUrl = e.ImageUrl
                })
                .FirstOrDefaultAsync();
        }

        public async Task<EditEventViewModel?> GetEventForEditAsync(Guid id)
        {
            return await context.Events
                .Where(e => e.Id == id && !e.IsDeleted)
                .Select(e => new EditEventViewModel
                {
                    Id = e.Id,
                    Name = e.Name,
                    Description = e.Description,
                    StartDate = e.StartDate,
                    Location = e.Location,
                    ImageUrl = e.ImageUrl
                })
                .FirstOrDefaultAsync();
        }

        public async Task EditEventAsync(EditEventViewModel model)
        {
            var eventToEdit = await context.Events
                .FirstOrDefaultAsync(e => e.Id == model.Id && !e.IsDeleted);

            if (eventToEdit == null)
            {
                return;
            }

            eventToEdit.Name = model.Name;
            eventToEdit.Description = model.Description;
            eventToEdit.StartDate = model.StartDate;
            eventToEdit.Location = model.Location;
            eventToEdit.ImageUrl = model.ImageUrl;

            await context.SaveChangesAsync();
        }

        public async Task DeleteEventAsync(Guid id)
        {
            var eventToDelete = await context.Events
                .FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);

            if (eventToDelete == null)
            {
                return;
            }

            eventToDelete.IsDeleted = true;

            await context.SaveChangesAsync();
        }
    }
}