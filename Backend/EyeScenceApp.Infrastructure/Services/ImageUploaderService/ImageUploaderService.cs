using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Enums;
using EyeScenceApp.Domain.Shared;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Infrastructure.Services
{
    public partial class ImageUploaderService : IImageUploaderService
    {
            

            

            

            

            

            

            

            
                    

                    

                    

                    

                    

                    

                    

                    
                    
                    
                        private readonly Cloudinary _cloudinary;
                        private readonly Cloudinaryx _cloudinarySettings;




                    


                    


            

        public ImageUploaderService(Cloudinaryx cloudinarySettings)
                        {
                            this._cloudinarySettings = cloudinarySettings ?? throw new ArgumentNullException(nameof(cloudinarySettings));

                            if (_cloudinarySettings == null)
                            {
                                throw new ArgumentNullException(nameof(_cloudinarySettings),
                                    "Cloudinary settings not found in configuration");
                            }

                            var account = new Account(
                                _cloudinarySettings.CloudName,
                            _cloudinarySettings.ApiKey,
                                _cloudinarySettings.ApiSecret
                            );

                            _cloudinary = new Cloudinary(account);
                        }
    }
}
