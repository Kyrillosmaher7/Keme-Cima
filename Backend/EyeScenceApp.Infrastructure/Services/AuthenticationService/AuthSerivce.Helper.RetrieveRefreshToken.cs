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
        public async Task<JwtResponse> RetrieveRefreshToken(ApplicationUser user, JwtSecurityToken jwtToken, string refreshToken, DateTime? expiryDate = null)
        {
            if (user == null)
                throw new SecurityTokenException("User does not exist.");

            if (jwtToken == null)
                throw new SecurityTokenException("Invalid access token.");

            await _userRepository.BeginTransactionAsync();

            try
            {
                // Atomically consume the old refresh token.
                var consumed =
                    await _refreshTokenRepository.TryConsumeRefreshTokenAsync(
                        refreshToken,
                        user.Id,
                        jwtToken.Id);

                if (!consumed)
                {
                    throw new SecurityTokenException("Refresh token is invalid, expired, or already consumed.");
                }

                // Generate and persist the new token pair.
                var newTokens = await GetJWTToken(user);

                // Commit old-token consumption and new-token creation together.
                await _userRepository.CommitTransactionAsync();

                return newTokens;
            }
            catch
            {
                await _userRepository.RollbackTransactionAsync();
                throw;
            }
        }
    }
}
