using AutoMapper;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.Crew.Base;
using EyeScenceApp.Application.DTOs.Images;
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
    public partial class SingleDocumantryService : ISingleDocumantryService
    {
            

            

            

            

            

            

            

            

            

            

            
                    

                    

                    

                    

                    

                    

                    

                    

                    

                    

                    
                    
                    
                        private readonly ISingleDocumentaryRepository _singleDocumentaryRepository;
                        private readonly ICelebirtyRepository _castRepository;
                        private readonly IImageRepository _imageRepository;
                        private readonly IImageUploaderService _imageUploader;
                        private readonly IMapper _mapper;
                        private readonly ResponseHandler _responseHandler;







                    


                    


            

        public SingleDocumantryService(ISingleDocumentaryRepository singleDocumentaryRepository, IMapper mapper, ResponseHandler responseHandler, IImageRepository imageRepository, IImageUploaderService imageUploader, ICelebirtyRepository castRepository)
                        {
                            _singleDocumentaryRepository = singleDocumentaryRepository;
                            _mapper = mapper;
                            _responseHandler = responseHandler;
                            _imageRepository = imageRepository;
                            _imageUploader = imageUploader;
                            _castRepository = castRepository;
                        }
    }
}
