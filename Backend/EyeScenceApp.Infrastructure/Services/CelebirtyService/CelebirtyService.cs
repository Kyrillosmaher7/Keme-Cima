using AutoMapper;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.Crew.Base;
using EyeScenceApp.Application.DTOs.Images;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Enums;
using EyeScenceApp.Domain.ProjectedModels;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using EyeScenceApp.Domain.Wrappers;
using Microsoft.IdentityModel.Tokens;

namespace EyeScenceApp.Infrastructure.Services
{
    public partial class CelebirtyService : ICelebirtyService
    {
            

            

            

            

            
                    

                    

                    

                    

                    
                    
                    

                        private readonly ICelebirtyRepository _celebirtyRepository;
                        private readonly IDigitalContentRepository _digitalContentRepository;
                        private readonly IMapper _mapper;
                        private readonly IImageRepository _imagesRepository;
                        private readonly ResponseHandler _responseHandler;





                    


                    


            

        public CelebirtyService(ICelebirtyRepository celebirtyRepository, IMapper mapper, IImageRepository imagesRepository, ResponseHandler responseHandler, IDigitalContentRepository digitalContentRepository)
                        {
                            _celebirtyRepository = celebirtyRepository;
                            _mapper = mapper;
                            _imagesRepository = imagesRepository;
                            _responseHandler = responseHandler;
                            _digitalContentRepository = digitalContentRepository;
                        }
    }
}
