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
        public string ExtractPublicIdFromUrl(string url)
                            {
                                try
                                {

                                    var uri = new Uri(url);
                                    var segments = uri.AbsolutePath.Split('/');


                                    var filename = segments[^1];


                                    var publicId = Path.GetFileNameWithoutExtension(filename);

                                    // If the image is in a folder, combine segments
                                    if (segments.Length > 5)
                                    {
                                        var folderPath = string.Join("/", segments.Skip(5).Take(segments.Length - 6));
                                        return string.IsNullOrEmpty(folderPath) ? publicId : $"{folderPath}/{publicId}";
                                    }

                                    return publicId;
                                }
                                catch
                                {
                                    return null;
                                }
                            }
    }
}
