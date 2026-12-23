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
        public async Task<Response<bool>> ConfirmEmailAsync(ConfirmEmailDTO dto)
        {
            if (dto == null)
                return _responseHandler.BadRequest<bool>(
                    "Confirmation request cannot be null.");

            if (string.IsNullOrWhiteSpace(dto.email) ||
                string.IsNullOrWhiteSpace(dto.Code))
            {
                return _responseHandler.BadRequest<bool>(
                    "Email and confirmation code are required.");
            }

            var isConfirmed =
                await _userRepository.ConfirmEmailAsync(
                    dto.email,
                    dto.Code);

            if (!isConfirmed)
                return _responseHandler.Failed<bool>(
                    "Email confirmation failed.");

            return _responseHandler.Success<bool>(
                true,
                "Email confirmed successfully.");
        }
    }
}
