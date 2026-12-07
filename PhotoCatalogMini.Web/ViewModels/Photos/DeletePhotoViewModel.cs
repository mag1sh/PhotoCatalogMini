namespace PhotoCatalogMini.Web.ViewModels.Photos
{
    public class DeletePhotoViewModel
    {
        public Guid PhotoId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string PhotographerName { get; set; } = string.Empty;
    }
}