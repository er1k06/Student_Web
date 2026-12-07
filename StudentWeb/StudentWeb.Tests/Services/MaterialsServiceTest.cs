
namespace StudentWeb.Tests.Services
{
    using Microsoft.AspNetCore.Http;
    using Microsoft.EntityFrameworkCore;
    using NUnit.Framework;
    using StudentWeb.Data;
    using StudentWeb.Models;
    using StudentWeb.Services;
    using StudentWeb.Services.Interfaces;
    using StudentWeb.Tests;
    using StudentWeb.ViewModels.Material;
    using System.IO;

    [TestFixture]
    public class MaterialServiceTests
    {
        private StudentWebDbContext context = null!;
        private IMaterialService materialService = null!;
        private TestWebHostEnvironment environment = null!;
        private string webRoot = null!;
        private Guid uploaderId;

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

            materialService = new MaterialService(context, environment);
            uploaderId = Guid.NewGuid();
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


        private Material CreateMaterial()
        {
            return new Material
            {
                Id = Guid.NewGuid(),
                Title = "Test material",
                Description = "Test description",
                FileName = "test.pdf",
                FilePath = "/uploads/materials/test.pdf",
                Category="Programming",
                UploaderId = uploaderId,
                Uploader = new StudentWeb.Data.Models.ApplicationUser
                {
                    Id = uploaderId,
                    UserName = "testuser"
                },
                UploadedOn = DateTime.UtcNow
            };
        }


        private IFormFile CreateFile(string fileName = "test.pdf")
        {
            var stream = new MemoryStream(new byte[] { 1, 2, 3, 4 });

            return new FormFile(stream, 0, stream.Length, "File", fileName)
            {
                Headers = new HeaderDictionary(),
                ContentType = "application/pdf"
            };
        }

        [Test]
        public async Task AddMaterialAsync_ShouldCreateMaterialSuccessfully()
        {
            var model = new CreateMaterialViewModel
            {
                Title = "New material",
                Description = "New description",
                Category = "Programming",
                File = CreateFile()
            };

            await materialService.AddMaterialAsync(model, uploaderId);

            var created = await context.Materials.FirstOrDefaultAsync();

            Assert.That(created, Is.Not.Null);
            Assert.That(created!.Title, Is.EqualTo("New material"));
            Assert.That(created.UploaderId, Is.EqualTo(uploaderId));
            Assert.That(File.Exists(
                Path.Combine(webRoot, created.FilePath.TrimStart('/')
                    .Replace('/', Path.DirectorySeparatorChar))), Is.True);
        }

        [Test]
        public async Task GetMaterialByIdAsync_ShouldReturnMaterial()
        {
            var material = CreateMaterial();

            await context.Materials.AddAsync(material);
            await context.SaveChangesAsync();

            var result = await materialService.GetMaterialByIdAsync(material.Id);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Id, Is.EqualTo(material.Id));
            Assert.That(result.Title, Is.EqualTo(material.Title));
        }

        [Test]
        public async Task GetMaterialByIdAsync_ShouldReturnNullForMissingMaterial()
        {
            var result = await materialService.GetMaterialByIdAsync(Guid.NewGuid());

            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task EditMaterialAsync_ShouldUpdateMaterialSuccessfully()
        {
            var material = CreateMaterial();

            await context.Materials.AddAsync(material);
            await context.SaveChangesAsync();

            var model = new EditMaterialViewModel
            {
                Id = material.Id,
                Title = "Updated material",
                Description = "Updated description"
            };

            await materialService.EditMaterialAsync(model);

            var updated = await context.Materials.FindAsync(material.Id);

            Assert.That(updated!.Title, Is.EqualTo("Updated material"));
            Assert.That(updated.Description, Is.EqualTo("Updated description"));
        }

        [Test]
        public void EditMaterialAsync_ShouldThrowForMissingMaterial()
        {
            var model = new EditMaterialViewModel
            {
                Id = Guid.NewGuid(),
                Title = "Updated material",
                Description = "Description"
            };

            Assert.ThrowsAsync<InvalidOperationException>(
                async () => await materialService.EditMaterialAsync(model));
        }

        [Test]
        public async Task DeleteMaterialAsync_ShouldRemoveMaterial()
        {
            var material = CreateMaterial();

            await context.Materials.AddAsync(material);
            await context.SaveChangesAsync();

            await materialService.DeleteMaterialAsync(material.Id);

            Assert.That(
                await context.Materials.AnyAsync(m => m.Id == material.Id),
                Is.False);
        }

        [Test]
        public void DeleteMaterialAsync_ShouldThrowForMissingMaterial()
        {
            Assert.ThrowsAsync<InvalidOperationException>(
                async () => await materialService.DeleteMaterialAsync(Guid.NewGuid()));
        }

        [Test]
        public async Task GetAllMaterialsAsync_ShouldReturnMaterials()
        {
            var material = CreateMaterial();

            await context.Materials.AddAsync(material);
            await context.SaveChangesAsync();

            var result = await materialService.GetAllMaterialsAsync();

            Assert.That(result.Count(), Is.EqualTo(1));
            Assert.That(result.First().Id, Is.EqualTo(material.Id));
        }
    }
}
