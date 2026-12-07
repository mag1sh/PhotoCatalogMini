using PhotoCatalogMini.Services.DTOs.Photos;

namespace PhotoCatalogMini.Services.Contracts
{
    public interface IPhotoService
    {
        Task<List<PhotoListDto>> GetAll();
        Task CreateAsync(CreatePhotoDto dto);
        Task<bool> ExistsAsync(string title, string photographerName);
    }
}