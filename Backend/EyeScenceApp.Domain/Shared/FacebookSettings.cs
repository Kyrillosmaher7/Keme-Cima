
namespace EyeScenceApp.Domain.Shared
{
    public sealed class FacebookSettings
    {
        public string AppId { get; set; } = string.Empty;

        public string AppSecret { get; set; } = string.Empty;

        public string GraphApiVersion { get; set; } = "v27.0";
    }

}