namespace EyeScenceApp.Domain.RepositoriesInterfaces
{
    public interface IUserContentInteractionRepository
    {
        /// <summary>Counts one click. Returns false when the content does not exist.</summary>
        Task<bool> RecordClickAsync(string userId, Guid digitalContentId, CancellationToken cancellationToken = default);
    }
}
