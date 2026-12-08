using PhotoCatalogMini.Services.DTOs.Photos;

namespace PhotoCatalogMini.Services.Contracts
{
    public interface IPhotoService
    {
        Task<List<PhotoListDto>> GetAll();
        Task CreateAsync(CreatePhotoDto dto);
        Task<PhotoEditDto?> GetByIdAsync(Guid id);
        Task<bool> UpdateAsync(PhotoEditDto dto);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> ExistsAsync(string title, string photographerName, Guid? excludeId = null);
    }
}