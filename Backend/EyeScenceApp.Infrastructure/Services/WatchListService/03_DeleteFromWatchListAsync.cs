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
        public async Task<Response<bool>> DeleteFromWatchListAsync(DeleteDigitalContentFromUserWatchListDTO dto)
                            {
                                if (dto == null)
                                {
                                    return _responseHandler.BadRequest<bool>("DTO cannot be null.");
                                }
                                if (Guid.Empty == dto.WatchListId)
                                {
                                    return _responseHandler.BadRequest<bool>("WatchList Item ID is invalid.");
                                }
                                if (string.IsNullOrEmpty(dto.UserId))
                                {
                                    return _responseHandler.BadRequest<bool>("User ID is invalid.");
                                }
                                var user = await _userRepository.GetByIdAsync(dto.UserId, true);
                                if (user == null)
                                {
                                    return _responseHandler.BadRequest<bool>("User does not exist.");
                                }
                                var WatchList = await _watchListRepository.GetByIdAsync(dto.WatchListId, true);

                                if (WatchList is null)
                                {
                                    return _responseHandler.BadRequest<bool>("This digital content is not in watch list.");
                                }
                                await _watchListRepository.DeleteAsync(WatchList);
                                user.DecreaseWatchListCount();
                                await _watchListRepository.SaveChangesAsync();
                                return _responseHandler.Success(true, "Digital content removed from watch list successfully.");
                            }
    }
}
