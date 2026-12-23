namespace EyeScenceApp.Domain.ProjectedModels
{
    public class DigitalContentCrewProjection
    {

        public Guid Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Image { get; set; }
        public string role { get; set; }
        public string? RoleName { get; set; }
        public int DisplayName { get; set; }
    }
}