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
        public async Task<Response<JwtResponse>> Login(LoginDTO dto)
        {
            if (dto == null)
                return _responseHandler.BadRequest<JwtResponse>("Login request cannot be null.");

            if (string.IsNullOrWhiteSpace(dto.email) || string.IsNullOrWhiteSpace(dto.Password))
            {
                return _responseHandler.BadRequest<JwtResponse>("Email and password are required.");
            }

            var user = await _userRepository.GetByEmailAsync(dto.email);

            if (user == null)
                return _responseHandler.Failed<JwtResponse>("Email or Password is incorrect.");

            var isValidPassword = await _userRepository.CheckPasswordAsync(user, dto.Password);

            if (!isValidPassword)
                return _responseHandler.Failed<JwtResponse>("Email or Password is incorrect.");

            if (!user.EmailConfirmed)
                return _responseHandler.Failed<JwtResponse>("Email is not confirmed yet.");

            var jwt = await GetJWTToken(user);

            return _responseHandler.Success(jwt, "User Login Successfully.");
        }
    }
}
