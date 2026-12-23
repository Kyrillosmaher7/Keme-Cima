using AutoMapper;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.DigitalContent;
using EyeScenceApp.Application.DTOs.WatcheByuser;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.RepositoriesInterfaces;

namespace EyeScenceApp.Infrastructure.Services
{
    public partial class WatchedByUserService : IWatchedByUserService
    {
        public async Task<Response<bool>> AddToWatchedAsync(AddDigitalContentToUserWatchedListDTO dto)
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
                                var isInWatchList = await _watchedyUserRepository.IsInWatchedListAsync(dto.UserId, dto.DigitalContentId);
                                if (isInWatchList)
                                {
                                    return _responseHandler.BadRequest<bool>("This digital content is already in watch list.");
                                }
                                var watched = _mapper.Map<WatchedByUser>(dto);
                                await _watchedyUserRepository.AddAsync(watched);
                                user.IncreaseWatchedHistoryCount();
                                await _watchedyUserRepository.SaveChangesAsync();
                                return _responseHandler.Success(true, "Digital content added to watch list successfully.");
                            }
    }
}
