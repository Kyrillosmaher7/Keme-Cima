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
        public async Task<Response<bool>> AddToWatchListAsync(AddDigitalContentToUserWatchListDTO dto)
                            {
                                if (Guid.Empty == dto.DigitalContentId)
                                {
                                    return _responseHandler.BadRequest<bool>("Digital Content ID is invalid.");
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
                                var isInWatchList = await _watchListRepository.IsInWatchListAsync(dto.UserId, dto.DigitalContentId);
                                if (isInWatchList)
                                {
                                    return _responseHandler.BadRequest<bool>("This digital content is already in watch list.");
                                }
                                var watchList = _mapper.Map<WatchList>(dto);
                                await _watchListRepository.AddAsync(watchList);
                                user.IncreaseWatchListCount();
                                await _watchListRepository.SaveChangesAsync();
                                return _responseHandler.Success(true, "Digital content added to watch list successfully.");
                            }
    }
}
