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
        public async Task<Response<IEnumerable<DigitalContentDTO>>> GetWatchedHistoryByUserIdAsync(string userId)
                            {
                                if (string.IsNullOrEmpty(userId))
                                {
                                    return _responseHandler.BadRequest<IEnumerable<DigitalContentDTO>>("User ID is invalid.");
                                }
                                var user = await _userRepository.GetByIdAsync(userId);
                                if (user == null)
                                {
                                    return _responseHandler.BadRequest<IEnumerable<DigitalContentDTO>>("User does not exist.");
                                }
                                if (!user.IsWatchedHistoryPublic)
                                    return _responseHandler.Unauthorized<IEnumerable<DigitalContentDTO>>("This user's watched history is private.");
                                var watchList = await _watchedyUserRepository.GetWatchedByUserIdAsync(userId);
                                if (watchList == null)
                                {
                                    return _responseHandler.NotFound<IEnumerable<DigitalContentDTO>>("No digital content found in watch list.");
                                }
                                var digitalContentDtos = _mapper.Map<IEnumerable<DigitalContentDTO>>(watchList.Select(w => w.DigitalContent));
                                return _responseHandler.Success(digitalContentDtos, "Watch list retrieved successfully.");
                            }
    }
}
