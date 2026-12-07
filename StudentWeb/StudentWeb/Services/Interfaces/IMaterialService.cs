namespace StudentWeb.Services.Interfaces
{
    using StudentWeb.ViewModels.Material;

    public interface IMaterialService
    {
        Task<IEnumerable<MaterialViewModel>> GetAllMaterialsAsync();

        Task<MaterialViewModel?> GetMaterialByIdAsync(Guid id);

        Task AddMaterialAsync(CreateMaterialViewModel model, Guid uploaderId);

        Task EditMaterialAsync(EditMaterialViewModel model);

        Task DeleteMaterialAsync(Guid id);
    }
}