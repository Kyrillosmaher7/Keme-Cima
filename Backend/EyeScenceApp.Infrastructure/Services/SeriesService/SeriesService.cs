using AutoMapper;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.EpisodeDTO;
using EyeScenceApp.Application.DTOs.Images;
using EyeScenceApp.Application.DTOs.Series;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.Enums;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using EyeScenceApp.Domain.Wrappers;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Infrastructure.Services
{
    public partial class SeriesService : ISeriesService
    {
            

            

            

            

            

            

            

            

            

            

            

            

            

            

            

            
                    

                    

                    

                    

                    

                    

                    

                    

                    

                    

                    

                    

                    

                    

                    

                    
                    
                    
                        private readonly ISeriesRepository _seriesRepository;
                        private readonly IEpisodeRepository _episodeRepository;
                        private readonly IImageRepository _imageRepository;
                        private readonly IImageUploaderService _imageUploaderService;
                        private readonly IMapper _mapper;
                        private readonly ResponseHandler _responseHandler;





                    


                    


            

        public SeriesService(ISeriesRepository seriesRepository, IEpisodeRepository episodeRepository, IMapper mapper, ResponseHandler responseHandler, IImageRepository imageRepository, IImageUploaderService imageUploaderService)
                        {
                            _seriesRepository = seriesRepository;
                            _episodeRepository = episodeRepository;
                            _mapper = mapper;
                            _responseHandler = responseHandler;
                            _imageRepository = imageRepository;
                            _imageUploaderService = imageUploaderService;
                        }
    }
}
