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
        public async Task<Response<JwtResponse>> FacebookLoginAsync(FacebookLoginDTO request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.AccessToken))
            {
                return _responseHandler.BadRequest<JwtResponse>("Facebook access token is required.");
            }

            // 1. Validate the Facebook token and retrieve the profile.
            FacebookUserInfo? facebookUser;

            try
            {
                facebookUser = await _facebookTokenValidator.ValidateTokenAsync(request.AccessToken);
            }
            catch (HttpRequestException)
            {
                return _responseHandler.BadRequest<JwtResponse>("Unable to verify Facebook authentication.");
            }

            if (facebookUser == null)
            {
                return _responseHandler.BadRequest<JwtResponse>("Invalid Facebook access token.");
            }

            // 2. Find an existing user linked to this Facebook account.
            const string provider = "Facebook";

            var user = await _userRepository.FindByLoginAsync(provider, facebookUser.Id);

            // 3. Create a new application user if this is their first login.
            if (user == null)
            {
                if (string.IsNullOrWhiteSpace(facebookUser.Email))
                {
                    return _responseHandler.BadRequest<JwtResponse>(
                        "Facebook did not provide an email address. " +
                        "Please provide and verify your email before registration.");
                }

                var email = facebookUser.Email.Trim();

                // Never automatically link an existing account by email.
                var existingUser = await _userRepository.GetByEmailAsync(email);

                if (existingUser != null)
                {
                    return _responseHandler.BadRequest<JwtResponse>(
                        "An account with this email already exists. " +
                        "Please sign in using your existing account and link Facebook.");
                }

                user = new ApplicationUser
                {
                    Email = email,
                    UserName = email,
                    FirstName = facebookUser.FirstName
                        ?? facebookUser.Name?.Split(' ').FirstOrDefault()
                        ?? "Facebook",

                    LastName = facebookUser.LastName ?? string.Empty,

                    // Do not assume that the returned email has passed
                    // your application's email verification process.
                    EmailConfirmed = false
                };

                // Create the application user.
                var createResult = await _userRepository.AddAsync(user);

                if (createResult is null)
                {

                    return _responseHandler.BadRequest<JwtResponse>($"Unable to create Facebook account Due to some Internal Errors!");
                }

                // Link the Facebook account to the newly created user.
                var loginResult = await _userRepository.AddLoginAsync(
                    user,
                    new UserLoginInfo(
                        provider,
                        facebookUser.Id,
                        provider));

                if (!loginResult.Succeeded)
                {
                    // Avoid leaving an application user without its
                    // intended external login association.
                    await _userRepository.DeleteAsync(user);

                    return _responseHandler.BadRequest<JwtResponse>(
                        "Unable to link the Facebook account.");
                }

                await _userRepository.AddToRoleAsync(user, "USER");

            }
            var jwt = await GetJWTToken(user);

            return _responseHandler.Success(jwt, "User Login Successfully.");
        }
    }
}
