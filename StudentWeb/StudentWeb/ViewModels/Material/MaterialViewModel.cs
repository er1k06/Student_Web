namespace StudentWeb.ViewModels.Material
{
    public class MaterialViewModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string FileName { get; set; } = null!;
        public string Categoty { get; set; } = null!;
        public string UploaderName { get; set; } = null!;
        public DateTime UploadedOn { get; set; }
    }
}
