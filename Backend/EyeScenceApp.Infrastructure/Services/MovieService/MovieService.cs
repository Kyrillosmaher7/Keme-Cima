using AutoMapper;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.Crew.Base;
using EyeScenceApp.Application.DTOs.Images;
using EyeScenceApp.Application.DTOs.Movies;
using EyeScenceApp.Application.DTOs.SingleDocumentries;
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
    public partial class MovieService : IMovieService
    {
            

            

            

            

            

            

            

            

            

            

            

            
                    

                    

                    

                    

                    

                    

                    

                    

                    

                    

                    

                    
                    
                    
                        private readonly IMapper _mapper;
                        private readonly IImageUploaderService _imageUploaderService;
                        private readonly IImageRepository _imageRepository;
                        private readonly IMovieRepository _movieRepository;
                        private readonly ICelebirtyRepository _celebirtyRepository;
                        private readonly ResponseHandler _responseHandler;






                    


                    


            

        public MovieService(IMapper mapper, IImageUploaderService imageUploaderService, IImageRepository imageRepository, IMovieRepository movieRepository, ResponseHandler responseHandler, ICelebirtyRepository celebirtyRepository)
                        {
                            _mapper = mapper;
                            _imageUploaderService = imageUploaderService;
                            _imageRepository = imageRepository;
                            _movieRepository = movieRepository;
                            _responseHandler = responseHandler;
                            _celebirtyRepository = celebirtyRepository;
                        }
    }
}
