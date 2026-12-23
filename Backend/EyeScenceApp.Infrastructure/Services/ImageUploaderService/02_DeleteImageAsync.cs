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
        public async Task<bool> DeleteImageAsync(string publicId)
                            {
                                if (string.IsNullOrWhiteSpace(publicId)) throw new ArgumentNullException(nameof(publicId));

                                var deleteParams = new DeletionParams(publicId);
                                var result = await _cloudinary.DestroyAsync(deleteParams);

                                return result.Result == "ok";
                            }
    }
}
