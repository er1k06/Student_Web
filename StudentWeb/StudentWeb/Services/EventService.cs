
namespace StudentWeb.Services
{
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.EntityFrameworkCore;
    using StudentWeb.Data;
    using StudentWeb.Data.Enums;
    using StudentWeb.Data.Response;
    using StudentWeb.Services.Interfaces;
    using StudentWeb.ViewModels.Event;

    public class EventService : IEventService
    {
        private readonly StudentWebDbContext context;
        private readonly IWebHostEnvironment environment;

        public EventService(
            StudentWebDbContext context,
            IWebHostEnvironment environment)
        {
            this.context = context;
            this.environment = environment;
        }

        private async Task<string?> UploadImageAsync(
            IFormFile? imageFile)
        {
            if (imageFile == null || imageFile.Length == 0)
            {
                return null;
            }

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };

            var extension = Path.GetExtension(imageFile.FileName)
                .ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
            {
                throw new InvalidOperationException(
                    "Only JPG, JPEG and PNG images are allowed.");
            }

            if (imageFile.Length > 5 * 1024 * 1024)
            {
                throw new InvalidOperationException(
                    "Image size cannot exceed 5 MB.");
            }

            var imagesFolder = Path.Combine(
                environment.WebRootPath,
                "images",
                "events");

            Directory.CreateDirectory(imagesFolder);

            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(imagesFolder, fileName);

            using (var fileStream = new FileStream(
                filePath,
                FileMode.Create))
            {
                await imageFile.CopyToAsync(fileStream);
            }

            return $"/images/events/{fileName}";
        }

        private void DeleteImage(string? imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
            {
                return;
            }

            var fileName = Path.GetFileName(imageUrl);

            var filePath = Path.Combine(
                environment.WebRootPath,
                "images",
                "events",
                fileName);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }

        public async Task<ServiceResponse<EventsPageViewModel>>
            GetAllEventsAsync(int page, int pageSize)
        {
            if (pageSize <= 0)
            {
                return new ServiceResponse<EventsPageViewModel>
                {
                    Status = ServiceResponseStatus.ValidationError,
                    ErrorMessages = new List<string>
                    {
                        "Page size must be greater than zero."
                    }
                };
            }

            var query = context.Events
                .Where(e => !e.IsDeleted)
                .OrderBy(e => e.StartDate);

            var totalEvents = await query.CountAsync();

            var totalPages = (int)Math.Ceiling(
                totalEvents / (double)pageSize);

            page = totalPages > 0
                ? Math.Clamp(page, 1, totalPages)
                : 1;

            var events = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new AllEventsIndexViewModel
                {
                    Id = e.Id,
                    Name = e.Name,
                    Description = e.Description,
                    StartDate = e.StartDate,
                    Location = e.Location,
                    ImageUrl = e.ImageUrl
                })
                .ToListAsync();

            var result = new EventsPageViewModel
            {
                Events = events,
                CurrentPage = page,
                TotalPages = totalPages
            };

            return new ServiceResponse<EventsPageViewModel>
            {
                Status = ServiceResponseStatus.Success,
                Data = result
            };
        }

        public async Task<ServiceResponse> AddEventAsync(
            CreateEventViewModel model)
        {
            string? imageUrl;

            try
            {
                imageUrl = await UploadImageAsync(model.ImageFile);
            }
            catch (InvalidOperationException exception)
            {
                return new ServiceResponse
                {
                    Status = ServiceResponseStatus.ValidationError,
                    ErrorMessages = new List<string>
                    {
                        exception.Message
                    }
                };
            }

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

            return new ServiceResponse
            {
                Status = ServiceResponseStatus.Success
            };
        }

        public async Task<ServiceResponse<EventDetailsViewModel>>
            GetEventDetailsAsync(Guid id)
        {
            var eventDetails = await context.Events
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

            if (eventDetails == null)
            {
                return new ServiceResponse<EventDetailsViewModel>
                {
                    Status = ServiceResponseStatus.NotFound,
                    ErrorMessages = new List<string>
                    {
                        "Event not found."
                    }
                };
            }

            return new ServiceResponse<EventDetailsViewModel>
            {
                Status = ServiceResponseStatus.Success,
                Data = eventDetails
            };
        }

        public async Task<ServiceResponse<EditEventViewModel>>
            GetEventForEditAsync(Guid id)
        {
            var eventModel = await context.Events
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

            if (eventModel == null)
            {
                return new ServiceResponse<EditEventViewModel>
                {
                    Status = ServiceResponseStatus.NotFound,
                    ErrorMessages = new List<string>
                    {
                        "Event not found."
                    }
                };
            }

            return new ServiceResponse<EditEventViewModel>
            {
                Status = ServiceResponseStatus.Success,
                Data = eventModel
            };
        }

        public async Task<ServiceResponse> EditEventAsync(
            EditEventViewModel model)
        {
            var eventToEdit = await context.Events
                .FirstOrDefaultAsync(e =>
                    e.Id == model.Id && !e.IsDeleted);

            if (eventToEdit == null)
            {
                return new ServiceResponse
                {
                    Status = ServiceResponseStatus.NotFound,
                    ErrorMessages = new List<string>
                    {
                        "Event not found."
                    }
                };
            }

            string? newImageUrl = null;

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                try
                {
                    newImageUrl = await UploadImageAsync(model.ImageFile);
                }
                catch (InvalidOperationException exception)
                {
                    return new ServiceResponse
                    {
                        Status = ServiceResponseStatus.ValidationError,
                        ErrorMessages = new List<string>
                        {
                            exception.Message
                        }
                    };
                }
            }

            var oldImageUrl = eventToEdit.ImageUrl;

            eventToEdit.Name = model.Name;
            eventToEdit.Description = model.Description;
            eventToEdit.StartDate = model.StartDate;
            eventToEdit.Location = model.Location;

            if (newImageUrl != null)
            {
                eventToEdit.ImageUrl = newImageUrl;
            }

            await context.SaveChangesAsync();

            if (newImageUrl != null)
            {
                DeleteImage(oldImageUrl);
            }

            return new ServiceResponse
            {
                Status = ServiceResponseStatus.Success
            };
        }

        public async Task<ServiceResponse> DeleteEventAsync(Guid id)
        {
            var eventToDelete = await context.Events
                .FirstOrDefaultAsync(e =>
                    e.Id == id && !e.IsDeleted);

            if (eventToDelete == null)
            {
                return new ServiceResponse
                {
                    Status = ServiceResponseStatus.NotFound,
                    ErrorMessages = new List<string>
                    {
                        "Event not found."
                    }
                };
            }

            var imageUrl = eventToDelete.ImageUrl;

            eventToDelete.IsDeleted = true;

            await context.SaveChangesAsync();

            DeleteImage(imageUrl);

            return new ServiceResponse
            {
                Status = ServiceResponseStatus.Success
            };
        }
    }
}
