using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Application.DTOs.Images
{
    public class ImageDTO
    {
        public Guid Id {get;set;}
        public Guid OwnerId {get;set;}
        public required string Url { get; set; } 
        public bool IsPrimary { get; set; } 
    }
}
