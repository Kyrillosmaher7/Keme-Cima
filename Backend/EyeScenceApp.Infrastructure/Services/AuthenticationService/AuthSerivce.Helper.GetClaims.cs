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
        public async Task<List<Claim>> GetClaims(ApplicationUser user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            var roles = await _userRepository.GetApplicationUserRolesAsync(user);

            var claims = new List<Claim>
                                {
                                    new Claim(ClaimTypes.NameIdentifier, user.Id),

                                    new Claim(ClaimTypes.Name,user.UserName ?? string.Empty),

                                    new Claim(ClaimTypes.Email,user.Email ?? string.Empty)
                                };

            if (!string.IsNullOrWhiteSpace(user.PhoneNumber))
            {
                claims.Add(new Claim(nameof(UserClaimModel.PhoneNumber), user.PhoneNumber));
            }

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            return claims;
        }
    }
}
