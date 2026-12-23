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
        private bool IsResetCodeValid(ApplicationUser user, string providedCode)
        {
            if (string.IsNullOrWhiteSpace(user.code) ||
                string.IsNullOrWhiteSpace(providedCode))
            {
                return false;
            }

            if (!user.ResetPasswordCodeExpiry.HasValue ||
                user.ResetPasswordCodeExpiry.Value <= DateTime.UtcNow)
            {
                return false;
            }

            var storedBytes = Encoding.UTF8.GetBytes(user.code);
            var providedBytes = Encoding.UTF8.GetBytes(providedCode);

            return storedBytes.Length == providedBytes.Length &&
                   CryptographicOperations.FixedTimeEquals(
                       storedBytes,
                       providedBytes);
        }
    }
}
