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
        public async Task<Response<bool>> ChangePasswordAsync(ChangePasswordDTO dto)
        {
            if (dto == null)
                return _responseHandler.BadRequest<bool>("Change password request cannot be null.");

            if (string.IsNullOrWhiteSpace(dto.OldPassword) || string.IsNullOrWhiteSpace(dto.NewPassword))
            {
                return _responseHandler.BadRequest<bool>("Old password and new password are required.");
            }

            // Get authenticated user from JWT claims.
            var userId = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                return _responseHandler.Failed<bool>("User is not authenticated.");

            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
                return _responseHandler.Failed<bool>("User not found.");

            await _userRepository.BeginTransactionAsync();

            try
            {
                // Change password 
                var result = await _userRepository.ChangePasswordAsync(
                    user,
                    dto.OldPassword,
                    dto.NewPassword);

                if (!result)
                {
                    await _userRepository.RollbackTransactionAsync();

                    return _responseHandler.Failed<bool>("Failed to change password. Check your old password and password requirements.");
                }

                // Revoke all existing refresh tokens.
                await _refreshTokenRepository.RevokeAllUserRefreshTokensAsync(user.Id);

                await _userRepository.CommitTransactionAsync();

                return _responseHandler.Success<bool>(true, "Password changed successfully. Please log in again.");
            }
            catch
            {
                await _userRepository.RollbackTransactionAsync();

                return _responseHandler.Failed<bool>("An error occurred while changing the password.");
            }
        }
    }
}
