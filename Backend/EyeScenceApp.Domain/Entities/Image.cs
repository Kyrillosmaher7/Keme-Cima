using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EyeScenceApp.Domain.Enums;

namespace EyeScenceApp.Domain.Entities
{
    public class Image
    {
        public Guid Id { get; set; }
        public ImageOwnerType OwnerType { get; set; }
        public Guid OwnerGuid { get; set; }
        public string Url { get; set; } = string.Empty;
        public bool IsPrimary { get; set; } = false;
        public string Source { get; set; } = string.Empty;
       
    }
}
