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
        public async Task<ImageUploadResult> UploadImageAsync(IFormFile imageFile, ImageFolder imageFolder)
                            {
                                if (imageFile == null || imageFile.Length == 0)
                                    throw new ArgumentException("Image file is required");

                                var folderName = GetFolderNameForImageType(imageFolder);
                                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(imageFile.FileName)}";

                                using var stream = imageFile.OpenReadStream();

                                var uploadParams = new ImageUploadParams
                                {
                                    File = new FileDescription(fileName, stream),
                                    PublicId = $"{folderName}/{Path.GetFileNameWithoutExtension(fileName)}",
                                    Overwrite = true,
                                    Folder = folderName,
                                    Transformation = new Transformation().Quality("auto").FetchFormat("auto")
                                };

                                var uploadResult = await _cloudinary.UploadAsync(uploadParams);

                                if (uploadResult.Error != null)
                                {
                                    throw new Exception($"Cloudinary upload error: {uploadResult.Error.Message}");
                                }

                                return uploadResult;
                            }
    }
}
