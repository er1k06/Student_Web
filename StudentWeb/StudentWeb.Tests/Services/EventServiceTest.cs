
namespace StudentWeb.Tests.Services
{
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.EntityFrameworkCore;
    using NUnit.Framework;
    using StudentWeb.Data;
    using StudentWeb.Data.Enums;
    using StudentWeb.Services;
    using StudentWeb.Services.Interfaces;
    using StudentWeb.Tests;
    using StudentWeb.ViewModels.Event;
    using System.IO;

    [TestFixture]
    public class EventServiceTests
    {
        private StudentWebDbContext context = null!;
        private IEventService eventService = null!;
        private TestWebHostEnvironment environment = null!;
        private string webRoot = null!;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<StudentWebDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            context = new StudentWebDbContext(options);

            webRoot = Path.Combine(
                Path.GetTempPath(),
                Guid.NewGuid().ToString());

            Directory.CreateDirectory(webRoot);

            environment = new TestWebHostEnvironment
            {
                WebRootPath = webRoot,
                ContentRootPath = webRoot
            };

            eventService = new EventService(context, environment);
        }

        [TearDown]
        public void TearDown()
        {
            context.Dispose();

            if (Directory.Exists(webRoot))
            {
                Directory.Delete(webRoot, true);
            }
        }

        private StudentWeb.Data.Models.Event CreateEvent(
            bool isDeleted = false,
            string name = "Test event",
            DateTime? startDate = null)
        {
            return new StudentWeb.Data.Models.Event
            {
                Id = Guid.NewGuid(),
                Name = name,
                Description = "Test description",
                StartDate = startDate ?? DateTime.UtcNow.AddDays(5),
                Location = "Plovdiv",
                IsDeleted = isDeleted
            };
        }

        private IFormFile CreateImage(
            string fileName = "event.jpg",
            byte[]? content = null)
        {
            var bytes = content ?? new byte[] { 1, 2, 3, 4 };
            var stream = new MemoryStream(bytes);

            return new FormFile(stream, 0, stream.Length, "ImageFile", fileName)
            {
                Headers = new HeaderDictionary(),
                ContentType = "image/jpeg"
            };
        }

        [Test]
        public async Task GetAllEventsAsync_ShouldReturnOnlyActiveEvents()
        {
            var active = CreateEvent();
            var deleted = CreateEvent(isDeleted: true);

            await context.Events.AddRangeAsync(active, deleted);
            await context.SaveChangesAsync();

            var response = await eventService.GetAllEventsAsync(1, 10);

            Assert.That(response.Status, Is.EqualTo(ServiceResponseStatus.Success));
            Assert.That(response.Data!.Events.Count, Is.EqualTo(1));
            Assert.That(response.Data.Events.First().Id, Is.EqualTo(active.Id));
        }

        [Test]
        public async Task GetAllEventsAsync_ShouldReturnValidationErrorForInvalidPageSize()
        {
            var response = await eventService.GetAllEventsAsync(1, 0);

            Assert.That(
                response.Status,
                Is.EqualTo(ServiceResponseStatus.ValidationError));
        }

        [Test]
        public async Task GetAllEventsAsync_ShouldPaginateEvents()
        {
            await context.Events.AddRangeAsync(
                CreateEvent(name: "Event 1", startDate: DateTime.UtcNow.AddDays(1)),
                CreateEvent(name: "Event 2", startDate: DateTime.UtcNow.AddDays(2)),
                CreateEvent(name: "Event 3", startDate: DateTime.UtcNow.AddDays(3)));

            await context.SaveChangesAsync();

            var response = await eventService.GetAllEventsAsync(1, 2);

            Assert.That(response.Status, Is.EqualTo(ServiceResponseStatus.Success));
            Assert.That(response.Data!.Events.Count, Is.EqualTo(2));
            Assert.That(response.Data.TotalPages, Is.EqualTo(2));
            Assert.That(response.Data.CurrentPage, Is.EqualTo(1));
        }

        [Test]
        public async Task GetEventDetailsAsync_ShouldReturnEvent()
        {
            var eventItem = CreateEvent();

            await context.Events.AddAsync(eventItem);
            await context.SaveChangesAsync();

            var response = await eventService.GetEventDetailsAsync(eventItem.Id);

            Assert.That(response.Status, Is.EqualTo(ServiceResponseStatus.Success));
            Assert.That(response.Data!.Id, Is.EqualTo(eventItem.Id));
            Assert.That(response.Data.Name, Is.EqualTo(eventItem.Name));
        }

        [Test]
        public async Task GetEventDetailsAsync_ShouldReturnNotFoundForMissingEvent()
        {
            var response = await eventService.GetEventDetailsAsync(Guid.NewGuid());

            Assert.That(response.Status, Is.EqualTo(ServiceResponseStatus.NotFound));
        }

        [Test]
        public async Task GetEventForEditAsync_ShouldReturnEvent()
        {
            var eventItem = CreateEvent();

            await context.Events.AddAsync(eventItem);
            await context.SaveChangesAsync();

            var response = await eventService.GetEventForEditAsync(eventItem.Id);

            Assert.That(response.Status, Is.EqualTo(ServiceResponseStatus.Success));
            Assert.That(response.Data!.Id, Is.EqualTo(eventItem.Id));
        }

        [Test]
        public async Task GetEventForEditAsync_ShouldReturnNotFoundForDeletedEvent()
        {
            var eventItem = CreateEvent(isDeleted: true);

            await context.Events.AddAsync(eventItem);
            await context.SaveChangesAsync();

            var response = await eventService.GetEventForEditAsync(eventItem.Id);

            Assert.That(response.Status, Is.EqualTo(ServiceResponseStatus.NotFound));
        }

        [Test]
        public async Task AddEventAsync_ShouldCreateEventSuccessfully()
        {
            var model = new CreateEventViewModel
            {
                Name = "New event",
                Description = "New description",
                StartDate = DateTime.UtcNow.AddDays(7),
                Location = "Sofia"
            };

            var response = await eventService.AddEventAsync(model);
            var created = await context.Events.FirstOrDefaultAsync();

            Assert.That(response.Status, Is.EqualTo(ServiceResponseStatus.Success));
            Assert.That(created, Is.Not.Null);
            Assert.That(created!.Name, Is.EqualTo("New event"));
            Assert.That(created.IsDeleted, Is.False);
        }

        [Test]
        public async Task AddEventAsync_ShouldReturnValidationErrorForInvalidImage()
        {
            var model = new CreateEventViewModel
            {
                Name = "New event",
                Description = "Description",
                StartDate = DateTime.UtcNow.AddDays(7),
                Location = "Sofia",
                ImageFile = CreateImage("event.gif")
            };

            var response = await eventService.AddEventAsync(model);

            Assert.That(
                response.Status,
                Is.EqualTo(ServiceResponseStatus.ValidationError));

            Assert.That(await context.Events.CountAsync(), Is.EqualTo(0));
        }

        [Test]
        public async Task EditEventAsync_ShouldUpdateEventSuccessfully()
        {
            var eventItem = CreateEvent();

            await context.Events.AddAsync(eventItem);
            await context.SaveChangesAsync();

            var model = new EditEventViewModel
            {
                Id = eventItem.Id,
                Name = "Updated event",
                Description = "Updated description",
                StartDate = DateTime.UtcNow.AddDays(10),
                Location = "Varna"
            };

            var response = await eventService.EditEventAsync(model);
            var updated = await context.Events.FindAsync(eventItem.Id);

            Assert.That(response.Status, Is.EqualTo(ServiceResponseStatus.Success));
            Assert.That(updated!.Name, Is.EqualTo("Updated event"));
            Assert.That(updated.Location, Is.EqualTo("Varna"));
        }

        [Test]
        public async Task EditEventAsync_ShouldReturnNotFoundForMissingEvent()
        {
            var model = new EditEventViewModel
            {
                Id = Guid.NewGuid(),
                Name = "Updated event",
                Description = "Description",
                StartDate = DateTime.UtcNow,
                Location = "Sofia"
            };

            var response = await eventService.EditEventAsync(model);

            Assert.That(response.Status, Is.EqualTo(ServiceResponseStatus.NotFound));
        }

        [Test]
        public async Task DeleteEventAsync_ShouldSoftDeleteEvent()
        {
            var eventItem = CreateEvent();

            await context.Events.AddAsync(eventItem);
            await context.SaveChangesAsync();

            var response = await eventService.DeleteEventAsync(eventItem.Id);
            var deleted = await context.Events.FindAsync(eventItem.Id);

            Assert.That(response.Status, Is.EqualTo(ServiceResponseStatus.Success));
            Assert.That(deleted!.IsDeleted, Is.True);
        }

        [Test]
        public async Task DeleteEventAsync_ShouldReturnNotFoundForMissingEvent()
        {
            var response = await eventService.DeleteEventAsync(Guid.NewGuid());

            Assert.That(response.Status, Is.EqualTo(ServiceResponseStatus.NotFound));
        }
    }
}
