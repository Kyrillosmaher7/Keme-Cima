using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.DigitalContent;
using EyeScenceApp.Application.DTOs.Favorites;
using EyeScenceApp.Application.DTOs.WatcheByuser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Application.IServices
{
    public interface IWatchedByUserService
    {
        Task<Response<IEnumerable<DigitalContentDTO>>> GetWatchedByUserAsync(string userId);
        Task<Response<IEnumerable<DigitalContentDTO>>> GetWatchedHistoryByUserIdAsync(string userId);
        Task<Response<bool>> AddToWatchedAsync(AddDigitalContentToUserWatchedListDTO dto);
        Task<Response<bool>> DeleteFromWatchedAsync(DeleteDigitalContentFromUserWatchedListDTO dto);

    }
}
