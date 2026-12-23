using AutoMapper;
using EyeScenceApp.Application.DTOs.Crew.Base;
using EyeScenceApp.Application.DTOs.SingleDocumentries;
using EyeScenceApp.Application.Mapping.DigitalContent;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.ProjectedModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Application.Mapping.Crew
{
    public class DirectorMappingProfile : Profile
    {
        public DirectorMappingProfile()
        {
            configureMappingBetweenDigitalContentCrewProjectionAndCrewDTO();
            configureMappingBetweenCelebirtyAndCelebirtyDTO();
        }


        void configureMappingBetweenCelebirtyAndCelebirtyDTO()
        {
            CreateMap<Celebrity, CelebirtyBaseDTO>();
        }
        void configureMappingBetweenDigitalContentCrewProjectionAndCrewDTO()
        {
            CreateMap<DigitalContentCrewProjection, CrewDTO>();
        }
    }
}
