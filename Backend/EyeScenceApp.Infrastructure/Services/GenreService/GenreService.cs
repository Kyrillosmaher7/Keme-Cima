using AutoMapper;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.Genres;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.Enums;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EyeScenceApp.Infrastructure.Services
{
    public partial class GenreService : IGenreService
    {
            

            

            

            

            

            
                    

                    

                    

                    

                    

                    
                    
                    
                        private readonly IGenreRepository _genreRepository;
                        private readonly IImageRepository _imageRepository;
                        private readonly IImageUploaderService _imageUploader;
                        private readonly ResponseHandler _responseHandler;
                        private readonly IMapper _mapper;




                    


                    


            

        public GenreService(
                            IGenreRepository genreRepository,
                            IImageRepository imageRepository,
                            IImageUploaderService imageUploader,
                            ResponseHandler responseHandler,
                            IMapper mapper)
                        {
                            _genreRepository = genreRepository;
                            _imageRepository = imageRepository;
                            _imageUploader = imageUploader;
                            _responseHandler = responseHandler;
                            _mapper = mapper;
                        }
    }
}
