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
        public async Task<Response<bool>> IsFavoriteAsync(IsDigitalContentToUserFavoriteListDTO dto)
                            {
                                if (Guid.Empty == dto.DigitalContentId)
                                {
                                    return _responseHandler.BadRequest<bool>("Digital Content ID is invalid.");
                                }
                                if (string.IsNullOrEmpty(dto.UserId))
                                {
                                    return _responseHandler.BadRequest<bool>("User ID is invalid.");
                                }
                                var user = await _userRepository.GetByIdAsync(dto.UserId);
                                if (user == null)
                                {
                                    return _responseHandler.BadRequest<bool>("User does not exist.");
                                }
                                var isFavorite = await _favoritesRepository.IsFavoriteAsync(dto.UserId, dto.DigitalContentId);
                                if (isFavorite)
                                {
                                    return _responseHandler.Success(true, "This digital content is in favorites.");
                                }
                                return _responseHandler.Success(false, "This digital content is not in favorites.");
                            }
    }
}
