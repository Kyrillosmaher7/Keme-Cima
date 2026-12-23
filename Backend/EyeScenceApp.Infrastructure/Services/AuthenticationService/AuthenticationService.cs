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
        private readonly JwtSettings _jwtSettings;
        private readonly ResponseHandler _responseHandler;
        private readonly IApplicationUserRepository _userRepository;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IEmailService _emailService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IFacebookTokenValidator _facebookTokenValidator;
        public AuthenticationService(
                            JwtSettings jwtSettings,
                            IApplicationUserRepository userRepository,
                            IRefreshTokenRepository refreshTokenRepository,
                            IEmailService emailService,
                            IHttpContextAccessor httpContextAccessor,
                            ResponseHandler responseHandler,
                            IFacebookTokenValidator facebookTokenValidator)
        {
            _jwtSettings = jwtSettings;
            _userRepository = userRepository;
            _refreshTokenRepository = refreshTokenRepository;
            _emailService = emailService;
            _httpContextAccessor = httpContextAccessor;
            _responseHandler = responseHandler;
            _facebookTokenValidator = facebookTokenValidator;
        }
    }
}
