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
            CreateMap<EditPhotoViewModel, PhotoEditDto>().ForMember(d => d.Categories, o => o.Ignore());
            CreateMap<PhotoEditDto, EditPhotoViewModel>().ForMember(d => d.Categories, o => o.MapFrom(s => string.Join(", ", s.Categories)));
            CreateMap<PhotoEditDto, DeletePhotoViewModel>();
        }
    }
}