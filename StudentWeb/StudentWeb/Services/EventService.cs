
namespace StudentWeb.Services
{
    using Microsoft.EntityFrameworkCore;
    using StudentWeb.Data;
    using StudentWeb.Services.Interfaces;
    using StudentWeb.ViewModels.Event;
    using System;


    public class EventService : IEventService
    {
        private readonly IWebHostEnvironment environment;

        public EventService(
            StudentWebDbContext context,
            IWebHostEnvironment environment)
        {
            this.context = context;
            this.environment = environment;
        }
        private readonly StudentWebDbContext context;

        public EventService(StudentWebDbContext context)
        {
            this.context = context;
        }
        private async Task<string?> UploadImageAsync(IFormFile? imageFile)
        {
            if (imageFile == null || imageFile.Length == 0)
            {
                return null;
            }

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };

            var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
            {
                throw new InvalidOperationException("Only JPG, JPEG and PNG images are allowed.");
            }

            if (imageFile.Length > 5 * 1024 * 1024)
            {
                throw new InvalidOperationException("Image size cannot exceed 5 MB.");
            }

            var imagesFolder = Path.Combine(
                environment.WebRootPath,
                "images",
                "events");

            Directory.CreateDirectory(imagesFolder);

            var fileName = $"{Guid.NewGuid()}{extension}";

            var filePath = Path.Combine(imagesFolder, fileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(fileStream);
            }

            return $"/images/events/{fileName}";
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
            var imageUrl = await UploadImageAsync(model.ImageFile);

            var newEvent = new Data.Models.Event
            {
                Id = Guid.NewGuid(),
                Name = model.Name,
                Description = model.Description,
                StartDate = model.StartDate,
                Location = model.Location,
                ImageUrl = imageUrl,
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

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var oldImageUrl = eventToEdit.ImageUrl;

                var newImageUrl = await UploadImageAsync(model.ImageFile);

                eventToEdit.ImageUrl = newImageUrl;

                await context.SaveChangesAsync();

                if (!string.IsNullOrEmpty(oldImageUrl))
                {
                    var oldFileName = Path.GetFileName(oldImageUrl);

                    var oldFilePath = Path.Combine(
                        environment.WebRootPath,
                        "images",
                        "events",
                        oldFileName);

                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }

                return;
            }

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

            var imageUrl = eventToDelete.ImageUrl;

            eventToDelete.IsDeleted = true;

            await context.SaveChangesAsync();

            if (!string.IsNullOrEmpty(imageUrl))
            {
                var fileName = Path.GetFileName(imageUrl);

                var filePath = Path.Combine(
                    environment.WebRootPath,
                    "images",
                    "events",
                    fileName);

                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }
        }
    }
}