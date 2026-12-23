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
        public async Task<Response<bool>> DeleteFromWatchedAsync(DeleteDigitalContentFromUserWatchedListDTO dto)
                            {

                                if (Guid.Empty == dto.WatchedId)
                                {
                                    return _responseHandler.BadRequest<bool>("Watche d History ID is invalid.");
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
                                var watched = await _watchedyUserRepository.GetByIdAsync(dto.WatchedId, true);

                                if (watched is null)
                                {
                                    return _responseHandler.BadRequest<bool>("This digital content is not in watch list.");
                                }

                                await _watchedyUserRepository.DeleteAsync(watched);
                                user.DecreaseWatchedHistoryCount();
                                await _watchedyUserRepository.SaveChangesAsync();
                                return _responseHandler.Success(true, "Digital content removed from watch list successfully.");
                            }
    }
}
