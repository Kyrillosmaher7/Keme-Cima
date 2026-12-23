using EyeScenceApp.Application.DTOs.Authentication;

namespace EyeScenceApp.Application.IServices
{
    public interface IFacebookTokenValidator
    {
        Task<FacebookUserInfo?> ValidateTokenAsync(string accessToken,CancellationToken cancellationToken = default);
    }
}