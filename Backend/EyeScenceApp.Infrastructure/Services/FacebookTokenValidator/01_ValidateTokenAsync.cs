using EyeScenceApp.Application.DTOs.Authentication;
using EyeScenceApp.Application.IServices;

namespace EyeScenceApp.Infrastructure.Services
{
    public partial class FacebookTokenValidator : IFacebookTokenValidator
    {
        public async Task<FacebookUserInfo?> ValidateTokenAsync(string accessToken, CancellationToken cancellationToken = default)
                            {
                                return new FacebookUserInfo{};
                            }
    }
}
