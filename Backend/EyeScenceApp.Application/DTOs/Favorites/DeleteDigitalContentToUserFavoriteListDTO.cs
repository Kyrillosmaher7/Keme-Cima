using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Application.DTOs.Favorites
{
    public class DeleteDigitalContentToUserFavoriteListDTO
    {
        public Guid ContentId { get; set; }
        public string UserId { get; set; }

    }
}
