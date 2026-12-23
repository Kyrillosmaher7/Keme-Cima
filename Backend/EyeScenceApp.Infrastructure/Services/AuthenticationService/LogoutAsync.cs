using EyeScenceApp.Application.Bases;
using EyeScenceApp.Application.DTOs.ApplicationUser;
using EyeScenceApp.Application.DTOs.Authentication;
using EyeScenceApp.Application.IServices;
using EyeScenceApp.Domain.Entities;
using EyeScenceApp.Domain.RepositoriesInterfaces;
using EyeScenceApp.Domain.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace EyeScenceApp.Infrastructure.Services
{
    public partial class AuthenticationService : IAuthenticationService
    {
        public async Task<Response<bool>> LogoutAsync(LogoutDTO request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                return _responseHandler.BadRequest<bool>("Refresh token is required.");
            }
            var userId = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
            {
                return _responseHandler.Unauthorized<bool>(
                    "User is not authenticated.");
            }


            var storedToken = await _refreshTokenRepository.GetByTokenAsync(request.RefreshToken);

            if (storedToken == null)
            {
                return _responseHandler.BadRequest<bool>(
                    "Invalid refresh token.");
            }

            if (storedToken.UserId != userId)
            {
                return _responseHandler.BadRequest<bool>("This refresh token does not belong to the authenticated user.");
            }

            if (storedToken.IsRevoked || storedToken.IsUsed)
            {
                return _responseHandler.BadRequest<bool>("Refresh token has already been revoked or used.");
            }

            await _refreshTokenRepository.RevokeTokenAsync(request.RefreshToken);

            return _responseHandler.Success<bool>(true, "Logged out successfully.");
        }
    }
}
