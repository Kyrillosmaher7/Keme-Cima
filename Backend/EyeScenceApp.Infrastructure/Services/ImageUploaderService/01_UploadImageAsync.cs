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
        public async Task<string> UploadImageAsync(Stream fileStream, string fileName)
                            {
                                if (fileStream == null) throw new ArgumentNullException(nameof(fileStream));
                                if (string.IsNullOrWhiteSpace(fileName)) throw new ArgumentNullException(nameof(fileName));

                                var uploadParams = new ImageUploadParams
                                {
                                    File = new FileDescription(fileName, fileStream),
                                    PublicId = Path.GetFileNameWithoutExtension(fileName),
                                    Overwrite = true,
                                    Transformation = new Transformation().Quality("auto").FetchFormat("auto")
                                };

                                var uploadResult = await _cloudinary.UploadAsync(uploadParams);

                                if (uploadResult.Error != null)
                                {
                                    throw new Exception($"Cloudinary upload error: {uploadResult.Error.Message}");
                                }

                                return uploadResult.SecureUrl.ToString();
                            }
    }
}
