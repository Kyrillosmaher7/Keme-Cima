using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Application.DTOs.WatcheByuser
{
    public class DeleteDigitalContentFromUserWatchedListDTO
    {
        public string UserId { get; set; }
        public Guid WatchedId { get; set; }
    }
}
