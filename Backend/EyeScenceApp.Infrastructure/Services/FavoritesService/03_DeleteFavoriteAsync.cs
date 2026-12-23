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
        public async Task<Response<bool>> DeleteFavoriteAsync(DeleteDigitalContentToUserFavoriteListDTO dto)
        {
            if (Guid.Empty == dto.ContentId)
            {
                return _responseHandler.BadRequest<bool>("Favorite ID is invalid.");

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
            user.DecreaseFavoritesCount();

            var favorite = await _favoritesRepository.GetByContentIdAndUserIdAsync(dto.ContentId, dto.UserId, true);
            if (favorite is null)
            {
                return _responseHandler.BadRequest<bool>("This digital content is already Not in favorites.");
            }

            await _favoritesRepository.DeleteAsync(favorite);
            await _favoritesRepository.SaveChangesAsync();
            return _responseHandler.Deleted<bool>(true, "Digital content Deleted from favorites successfully.");
        }
    }
}
