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
        public async Task<Response<IEnumerable<DigitalContentDTO>>> GetFavoritesByUserIdAsync(string userId)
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
                                if (!user.IsFavoritesPublic)
                                    return _responseHandler.Unauthorized<IEnumerable<DigitalContentDTO>>("This user's Rate List is private.");

                                var favorites = await _favoritesRepository.GetFavoritesByUserIdAsync(userId);
                                if (favorites == null)
                                {
                                    return _responseHandler.BadRequest<IEnumerable<DigitalContentDTO>>("No favorites found for this user.");
                                }
                                var digitalContentDtos = _mapper.Map<IEnumerable<DigitalContentDTO>>(favorites.Select(f => f.DigitalContent));
                                return _responseHandler.Success(digitalContentDtos, "Favorites retrieved successfully.");

                            }
    }
}
