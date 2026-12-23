using AutoMapper;
using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.DigitalContent;
using EyeScenceApp.Application.DTOs.Favorites;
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
    public partial class FavoritesService : IFavoritesService
    {
        public async Task<Response<bool>> ClearFavoritesAsync(string userId)
                            {
                                if (string.IsNullOrEmpty(userId))
                                {
                                    return _responseHandler.BadRequest<bool>("User ID is invalid.");

                                }
                                var user = await _userRepository.GetByIdAsync(userId, true);
                                if (user == null)
                                {
                                    return _responseHandler.BadRequest<bool>("User does not exist.");
                                }
                                user.ClearFavoritesCount();
                                await _favoritesRepository.SaveChangesAsync();
                                var result = await _favoritesRepository.ClearFavoritesAsync(userId);
                                if (!result)
                                {
                                    return _responseHandler.BadRequest<bool>("Failed to clear favorites.");
                                }
                                return _responseHandler.Deleted(true, "Favorites cleared successfully.");
                            }
    }
}
