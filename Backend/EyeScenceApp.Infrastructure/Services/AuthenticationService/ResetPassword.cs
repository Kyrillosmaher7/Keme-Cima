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
        public async Task<Response<bool>> ResetPassword(ResetPasswordDTO dto)
        {
            if (dto == null)
                return _responseHandler.BadRequest<bool>(
                    "Reset password request cannot be null.");

            if (string.IsNullOrWhiteSpace(dto.Email) ||
                string.IsNullOrWhiteSpace(dto.Code) ||
                string.IsNullOrWhiteSpace(dto.NewPassword))
            {
                return _responseHandler.BadRequest<bool>(
                    "Email, reset code and new password are required.");
            }

            var user = await _userRepository.GetByEmailAsync(
                dto.Email,
                true);

            if (user == null)
                return _responseHandler.Failed<bool>(
                    "Invalid email or reset code.");

            if (!IsResetCodeValid(user, dto.Code))
                return _responseHandler.Failed<bool>(
                    "Invalid or expired reset code.");

            await _userRepository.BeginTransactionAsync();

            try
            {
                // Remove the existing password if one exists.
                if (await _userRepository.HasPasswordAsync(user))
                {
                    await _userRepository.RemovePasswordAsync(user);
                }

                if (await _userRepository.HasPasswordAsync(user))
                {
                    throw new InvalidOperationException(
                        "Failed to remove the existing password.");
                }

                // Add the new password using ASP.NET Identity.
                await _userRepository.AddPasswordAsync(
                    user,
                    dto.NewPassword);

                // Verify that the password was actually added.
                if (!await _userRepository.HasPasswordAsync(user))
                {
                    throw new InvalidOperationException(
                        "Failed to set the new password.");
                }

                // Invalidate the reset code after successful reset.
                user.code = null;
                user.ResetPasswordCodeExpiry = null;

                var updateResult =
                    await _userRepository.UpdateApplicationUserAsync(
                        user);

                if (!updateResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Failed to update user information.");
                }
                await _refreshTokenRepository.RevokeAllUserRefreshTokensAsync(user.Id);

                await _userRepository.CommitTransactionAsync();

                return _responseHandler.Success<bool>(
                    true,
                    "Password reset successfully.");
            }
            catch
            {
                await _userRepository.RollbackTransactionAsync();

                return _responseHandler.Failed<bool>(
                    "An error occurred while resetting the password.");
            }
        }
    }
}
