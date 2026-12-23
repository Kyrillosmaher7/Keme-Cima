using AutoMapper;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.DigitalContent;
using EyeScenceApp.Application.DTOs.Favorites;
using EyeScenceApp.Application.DTOs.WatchList;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Infrastructure.Services
{
    public partial class WatchListService : IWatchListService
    {
        public async Task<Response<bool>> ClearWatchListAsync(string userId)
                            {
                                if (userId == null)
                                {
                                    return _responseHandler.BadRequest<bool>("User ID is invalid.");
                                }
                                var user = await _userRepository.GetByIdAsync(userId);
                                if (user == null)
                                {
                                    return _responseHandler.BadRequest<bool>("User does not exist.");
                                }
                                var isCleared = await _watchListRepository.ClearWatchListAsync(userId);
                                if (!isCleared)
                                {
                                    return _responseHandler.BadRequest<bool>("Failed to clear watch list.");
                                }
                                user.ClearWatchListCount();
                                await _watchListRepository.SaveChangesAsync();
                                return _responseHandler.Success(true, "Watch list cleared successfully.");
                            }
    }
}
