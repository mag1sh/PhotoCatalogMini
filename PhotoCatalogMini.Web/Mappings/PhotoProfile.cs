using AutoMapper;
using PhotoCatalogMini.Services.DTOs.Photos;
using PhotoCatalogMini.Web.ViewModels.Photos;

namespace PhotoCatalogMini.Web.Mappings
{
    public class PhotoProfile : Profile
    {
        public PhotoProfile()
        {
            CreateMap<CreatePhotoViewModel, CreatePhotoDto>().ForMember(d => d.Categories, o => o.Ignore());
        }
    }
}