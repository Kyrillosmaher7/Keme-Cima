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
        public async Task<Response<bool>> SendResetPasswordCode(SendResetCodeCommandModel model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.Email))
            {
                return _responseHandler.BadRequest<bool>("Email is required.");
            }

            try
            {
                var user = await _userRepository.GetByEmailAsync(
                    model.Email,
                    true);

                // Avoid exposing whether an email is registered.
                if (user == null)
                {
                    return _responseHandler.Success<bool>(
                        true,
                        "If the account exists, a reset code will be sent.");
                }

                var resetCode = RandomNumberGenerator
                    .GetInt32(0, 1_000_000)
                    .ToString("D6");

                user.code = resetCode;

                user.ResetPasswordCodeExpiry =
                    DateTime.UtcNow.AddMinutes(10);

                var updateResult =
                    await _userRepository.UpdateApplicationUserAsync(
                        user);

                if (!updateResult.Succeeded)
                {
                    return _responseHandler.Failed<bool>(
                        "Failed to generate password reset code.");
                }

                // Save the code before sending the email.
                // Do not keep a database transaction open while
                // waiting for an external email service.
                await _emailService.SendPasswordResetEmailAsync(
                    user.Email!,
                    "Reset Password",
                    resetCode);

                return _responseHandler.Success<bool>(
                    true,
                    "If the account exists, a reset code will be sent.");
            }
            catch (Exception)
            {
                return _responseHandler.Failed<bool>(
                    "Failed to send password reset code.");
            }
        }
    }
}
