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
        public async Task<(string, DateTime?)> ValidateDetails(JwtSecurityToken jwtToken, string accessToken, string refreshToken)
        {
            if (jwtToken == null)
                throw new SecurityTokenException("Invalid access token.");

            var userId = GetUserIdFromToken(jwtToken);

            if (string.IsNullOrWhiteSpace(userId))
                throw new SecurityTokenException(
                    "User ID is missing from access token.");

            var storedRefreshToken = await _refreshTokenRepository.GetByTokenAsync(refreshToken);

            if (storedRefreshToken == null)
                throw new SecurityTokenException("Refresh token does not exist.");

            if (storedRefreshToken.UserId != userId)
                throw new SecurityTokenException("Refresh token does not belong to this user.");

            if (storedRefreshToken.ExpiryDate <= DateTime.UtcNow)
                throw new SecurityTokenException("Refresh token has expired.");

            if (storedRefreshToken.IsUsed || storedRefreshToken.IsRevoked)
            {
                throw new SecurityTokenException("Refresh token has already been used or revoked.");
            }

            if (storedRefreshToken.JwtId != jwtToken.Id)
                throw new SecurityTokenException("Access token and refresh token do not match.");

            if (storedRefreshToken.Token != accessToken)
                throw new SecurityTokenException("Access token does not match the stored token.");

            return (userId, storedRefreshToken.ExpiryDate);
        }
    }
}
