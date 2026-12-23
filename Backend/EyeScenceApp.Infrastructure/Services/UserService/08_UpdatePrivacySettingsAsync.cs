using AutoMapper;
using CloudinaryDotNet.Actions;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.ApplicationUser;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using EyeScenceApp.Domain.Wrappers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EyeScenceApp.Infrastructure.Services
{
    public partial class UserService : IUserService
    {
        public async Task<Response<PrivacySettingsDTO>> UpdatePrivacySettingsAsync(string userId, PrivacySettingsDTO privacySettings)
                            {
                                if (string.IsNullOrWhiteSpace(userId))
                                {
                                    return _responseHandler.Unauthorized<PrivacySettingsDTO>("User is not authenticated.");
                                }

                                if (privacySettings == null)
                                {
                                    return _responseHandler.BadRequest<PrivacySettingsDTO>("Privacy settings cannot be null.");
                                }
                                var user = await _ApplicationUserRepository.GetByIdAsync(userId, true);

                                if (user is null)
                                {
                                    return _responseHandler.NotFound<PrivacySettingsDTO>("User Not Found!");
                                }

                                user.IsWatchedHistoryPublic = privacySettings.IsWatchedHistoryPublic;
                                user.IsWatchListPublic = privacySettings.IsWatchListPublic;
                                user.IsRatingsPublic = privacySettings.IsRatingsPublic;
                                user.IsFavoritesPublic = privacySettings.IsFavoritesPublic;
                                await _ApplicationUserRepository.SaveChangesAsync();
                                var updatedSettings = new PrivacySettingsDTO
                                {
                                    IsWatchedHistoryPublic = user.IsWatchedHistoryPublic,
                                    IsWatchListPublic = user.IsWatchListPublic,
                                    IsRatingsPublic = user.IsRatingsPublic,
                                    IsFavoritesPublic = user.IsFavoritesPublic
                                };

                                return _responseHandler.Success(
                                    updatedSettings,
                                    "Privacy settings updated successfully.");
                            }
    }
}
