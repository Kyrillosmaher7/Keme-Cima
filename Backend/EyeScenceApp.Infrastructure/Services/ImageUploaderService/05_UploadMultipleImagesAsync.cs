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
        public async Task<IEnumerable<ImageUploadResult>> UploadMultipleImagesAsync(
                                IEnumerable<IFormFile> imageFiles, ImageFolder imageType)
                            {
                                if (imageFiles == null || !imageFiles.Any())
                                    throw new ArgumentException("At least one image file is required");

                                var uploadTasks = imageFiles.Select(file => UploadImageAsync(file, imageType));
                                return await Task.WhenAll(uploadTasks);
                            }
    }
}
