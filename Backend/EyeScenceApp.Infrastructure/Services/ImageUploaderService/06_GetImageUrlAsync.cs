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
        public async Task<string> GetImageUrlAsync(string imageName)
                            {
                                if (string.IsNullOrWhiteSpace(imageName))
                                    throw new ArgumentNullException(nameof(imageName));

                                var result = await _cloudinary.GetResourceAsync(imageName);
                                return result.SecureUrl;
                            }
    }
}
