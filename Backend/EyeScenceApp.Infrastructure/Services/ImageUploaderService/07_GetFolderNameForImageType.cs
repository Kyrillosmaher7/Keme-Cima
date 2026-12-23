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
        private string GetFolderNameForImageType(ImageFolder imageType)
                            {
                                return imageType switch
                                {
                                    ImageFolder.CelebirtiesImages => "CelebirtiesImages",
                                    ImageFolder.DigitalContentsImages => "DigitalContentsImages",
                                    ImageFolder.Genres => "GenresImages",
                                    _ => "others"
                                };
                            }
    }
}
