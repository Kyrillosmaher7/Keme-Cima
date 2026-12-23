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
        public async Task<JwtResponse> GetJWTToken(ApplicationUser user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            if (string.IsNullOrWhiteSpace(_jwtSettings.Key))
                throw new InvalidOperationException("JWT signing key is not configured.");

            var now = DateTime.UtcNow;

            var accessTokenExpiry = now.AddMinutes(_jwtSettings.AccessTokenLifetimeMinutes);

            var refreshTokenExpiry = now.AddDays(_jwtSettings.RefreshTokenLifetimeDays);

            var claims = await GetClaims(user);

            var jwtId = Guid.NewGuid().ToString();

            claims.Add(new Claim(
                JwtRegisteredClaimNames.Jti,
                jwtId));

            var jwtToken = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                notBefore: now,
                expires: accessTokenExpiry,
                signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key)),
                    SecurityAlgorithms.HmacSha256Signature)
            );

            var accessToken =
                new JwtSecurityTokenHandler().WriteToken(jwtToken);

            // Generate a cryptographically secure refresh token.
            var refreshTokenValue = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));

            var refreshToken = new RefreshToken
            {
                UserName = user.UserName,
                TokenString = refreshTokenValue,
                ExpireAt = refreshTokenExpiry
            };

            var userRefreshToken = new UserRefreshToken
            {
                AddedTime = now,
                ExpiryDate = refreshTokenExpiry,

                IsUsed = false,
                IsRevoked = false,

                JwtId = jwtId,

                RefreshToken = refreshTokenValue,

                Token = accessToken,

                UserId = user.Id
            };

            await _refreshTokenRepository.AddAsync(userRefreshToken);

            return new JwtResponse
            {
                refreshToken = refreshToken,
                AccessToken = accessToken
            };
        }
    }
}
