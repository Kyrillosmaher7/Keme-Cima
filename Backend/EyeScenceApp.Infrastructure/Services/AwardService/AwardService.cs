using AutoMapper;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.Awards;
using EyeScenceApp.Application.DTOs.Awards.CelebirtyAwards;
using EyeScenceApp.Application.DTOs.Awards.DigitalContentAwards;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.Enums;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Infrastructure.Services
{
    public partial class AwardService : IAwardService
    {
            

            

            

            

            

            

            

            

            

            

            

            

            

            

            

            

            

            

            

            
                    

                    

                    

                    

                    

                    

                    

                    

                    

                    

                    

                    

                    

                    

                    

                    

                    

                    

                    

                    
                        // Celebirty Awards Methods
















                    
                    
                        private readonly IAwardRepository _awardRepository;
                        private readonly IImageRepository _imageRepository;
                        private readonly IImageUploaderService _imageUploaderService;
                        private readonly IDigitalContentRepository _digitalContentRepository;
                        private readonly ICelebirtyRepository _celebirtyRepository;
                        private readonly IMapper _mapper;
                        private readonly ResponseHandler _responseHandler;




                    


                    


            

        public AwardService(IAwardRepository awardRepository, IImageRepository imageRepository, IImageUploaderService imageUploaderService, IDigitalContentRepository digitalContentRepository, ICelebirtyRepository celebirtyRepository, IMapper mapper, ResponseHandler responseHandler)
                        {
                            _awardRepository = awardRepository ?? throw new ArgumentNullException(nameof(awardRepository));
                            _imageRepository = imageRepository ?? throw new ArgumentNullException(nameof(imageRepository));
                            _imageUploaderService = imageUploaderService ?? throw new ArgumentNullException(nameof(imageUploaderService));
                            _digitalContentRepository = digitalContentRepository ?? throw new ArgumentNullException(nameof(digitalContentRepository));
                            _celebirtyRepository = celebirtyRepository ?? throw new ArgumentNullException(nameof(celebirtyRepository));
                            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
                            _responseHandler = responseHandler ?? throw new ArgumentNullException(nameof(responseHandler));
                        }
    }
}
