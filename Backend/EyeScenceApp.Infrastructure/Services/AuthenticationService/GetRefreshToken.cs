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
        public async Task<Response<JwtResponse>> GetRefreshToken(RefreshTokenCommandDTO request)
        {
            if (request == null)
                return _responseHandler.BadRequest<JwtResponse>("Refresh token request cannot be null.");

            if (string.IsNullOrWhiteSpace(request.AccessToken) || string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                return _responseHandler.BadRequest<JwtResponse>("Access token and refresh token are required.");
            }

            try
            {
                // Validate signature
                var jwtToken = ValidateAccessTokenForRefresh(request.AccessToken);

                var userId = GetUserIdFromToken(jwtToken);

                if (string.IsNullOrWhiteSpace(userId))
                    return _responseHandler.BadRequest<JwtResponse>("Invalid User ID.");

                var user = await _userRepository.GetByIdAsync(userId);

                if (user == null)
                    return _responseHandler.BadRequest<JwtResponse>("User not found.");

                // Verify the refresh token and its relationship
                // with the supplied access token.
                await ValidateDetails(jwtToken, request.AccessToken, request.RefreshToken);

                var newTokens = await RetrieveRefreshToken(
                    user,
                    jwtToken,
                    request.RefreshToken);

                return _responseHandler.Success(
                    newTokens,
                    "Tokens refreshed successfully.");
            }
            catch (SecurityTokenException ex)
            {
                return _responseHandler.BadRequest<JwtResponse>(
                    ex.Message);
            }
            catch (ArgumentException)
            {
                return _responseHandler.BadRequest<JwtResponse>(
                    "Invalid token format.");
            }
        }
    }
}
