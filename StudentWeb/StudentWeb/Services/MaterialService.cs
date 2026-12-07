namespace StudentWeb.Services
{
    using Microsoft.EntityFrameworkCore;
    using StudentWeb.Data;
    using StudentWeb.Models;
    using StudentWeb.ViewModels.Material;
    using StudentWeb.Services.Interfaces;
    public class MaterialService : IMaterialService
    {
        private readonly StudentWebDbContext context;
        private readonly IWebHostEnvironment environment;

        public MaterialService(
            StudentWebDbContext context,
            IWebHostEnvironment environment)
        {
            this.context = context;
            this.environment = environment;
        }

        public async Task<IEnumerable<MaterialViewModel>> GetAllMaterialsAsync()
        {
            return await context.Materials
                .Include(m => m.Uploader)
                .Select(m => new MaterialViewModel
                {
                    Id = m.Id,
                    Title = m.Title,
                    Description = m.Description,
                    FileName = m.FileName,
                    FilePath = m.FilePath,
                    Category = m.Category,
                    UploaderName = m.Uploader.UserName,
                    UploadedOn = m.UploadedOn
                })
                .ToListAsync();
        }

        public async Task<MaterialViewModel?> GetMaterialByIdAsync(Guid id)
        {
            return await context.Materials
                .Include(m => m.Uploader)
                .Where(m => m.Id == id)
                .Select(m => new MaterialViewModel
                {
                    Id = m.Id,
                    Title = m.Title,
                    Description = m.Description,
                    FileName = m.FileName,
                    FilePath = m.FilePath,
                    Category = m.Category,
                    UploaderName = m.Uploader.UserName,
                    UploadedOn = m.UploadedOn
                })
                .FirstOrDefaultAsync();
        }

        public async Task AddMaterialAsync(
            CreateMaterialViewModel model, Guid uploaderId)
        {
            string uploadsFolder = Path.Combine(
                environment.WebRootPath,
                "uploads",
                "materials");

            Directory.CreateDirectory(uploadsFolder);

            string fileExtension = Path.GetExtension(model.File.FileName);
            string storedFileName = $"{Guid.NewGuid()}{fileExtension}";

            string filePath = Path.Combine(
                uploadsFolder,
                storedFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await model.File.CopyToAsync(stream);
            }

            var material = new Material
            {
                Id = Guid.NewGuid(),
                Title = model.Title,
                Description = model.Description,
                Category = model.Category,
                FileName = Path.GetFileName(model.File.FileName),
                FilePath = $"/uploads/materials/{storedFileName}",
                UploadedOn = DateTime.UtcNow,
                UploaderId = uploaderId
            };

            await context.Materials.AddAsync(material);
            await context.SaveChangesAsync();
        }

        public async Task EditMaterialAsync(EditMaterialViewModel model)
        {
            var material = await context.Materials
                .FirstOrDefaultAsync(m => m.Id == model.Id);

            if (material == null)
            {
                throw new InvalidOperationException("Material not found.");
            }

            material.Title = model.Title;
            material.Description = model.Description;
            material.Category = model.Category;

            if (model.File != null)
            {
                string uploadsFolder = Path.Combine(
                    environment.WebRootPath,
                    "uploads",
                    "materials");

                string oldFilePath = Path.Combine(
                    environment.WebRootPath,
                    material.FilePath.TrimStart('/').Replace(
                        '/', Path.DirectorySeparatorChar));

                string fileExtension = Path.GetExtension(model.File.FileName);
                string storedFileName = $"{Guid.NewGuid()}{fileExtension}";

                string newFilePath = Path.Combine(
                    uploadsFolder,
                    storedFileName);

                using (var stream = new FileStream(
                    newFilePath, FileMode.Create))
                {
                    await model.File.CopyToAsync(stream);
                }

                if (File.Exists(oldFilePath))
                {
                    File.Delete(oldFilePath);
                }

                material.FileName = Path.GetFileName(model.File.FileName);
                material.FilePath = $"/uploads/materials/{storedFileName}";
            }

            await context.SaveChangesAsync();
        }

        public async Task DeleteMaterialAsync(Guid id)
        {
            var material = await context.Materials
                .FirstOrDefaultAsync(m => m.Id == id);

            if (material == null)
            {
                throw new InvalidOperationException("Material not found.");
            }

            string filePath = Path.Combine(
                environment.WebRootPath,
                material.FilePath.TrimStart('/').Replace(
                    '/', Path.DirectorySeparatorChar));

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            context.Materials.Remove(material);

            await context.SaveChangesAsync();
        }
    }
}
