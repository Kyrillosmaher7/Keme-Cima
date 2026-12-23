

using AutoMapper;
using EyeScenceApp.Application.DTOs.WatcheByuser;
using EyeScenceApp.Domain.Entities;


namespace EyeScenceApp.Application.Mapping.WatchedByUsers
{
    public class WatchedByuserProfileMapping : Profile
    {
        public WatchedByuserProfileMapping()
        {
            CreateMapBetweenAddWatchedByUserDTOandWatchedByUser();

        }
    



        void CreateMapBetweenAddWatchedByUserDTOandWatchedByUser()
        {
            CreateMap <AddDigitalContentToUserWatchedListDTO, WatchedByUser > ()
              .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
              .ForMember(dest => dest.DigitalContentId, opt => opt.MapFrom(src => src.DigitalContentId));

        }
        
    }
}
