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
        private JwtSecurityToken ValidateAccessTokenForRefresh(string accessToken)
        {
            var tokenHandler = new JwtSecurityTokenHandler();

            tokenHandler.ValidateToken(
                accessToken,
                GetTokenValidationParameters(validateLifetime: false),
                out SecurityToken validatedToken);

            if (validatedToken is not JwtSecurityToken jwtToken)
                throw new SecurityTokenException("Invalid access token.");

            if (jwtToken.ValidFrom > DateTime.UtcNow.AddMinutes(1))
            {
                throw new SecurityTokenException("Access token is not active yet.");
            }

            return jwtToken;
        }
    }
}
