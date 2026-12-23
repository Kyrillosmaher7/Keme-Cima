using AutoMapper;
using EyeScenceApp.Application.DTOs.Images;
using EyeScenceApp.Domain.Entities;
namespace EyeScenceApp.Application.Mapping.Images
{
    public class ImageProfile : Profile
    {
        public ImageProfile()
        {
            CreateMap<Image, ImageDTO>()
            .ForMember(dest => dest.OwnerId, opt => opt.MapFrom(src => src.OwnerGuid));
        }
    }

}