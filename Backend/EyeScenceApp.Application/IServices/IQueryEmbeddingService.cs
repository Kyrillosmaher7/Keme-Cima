namespace EyeScenceApp.Application.IServices
{
    public interface IQueryEmbeddingService
    {
        Task<float[]> GenerateQueryEmbeddingAsync(string query, CancellationToken cancellationToken = default);
    }

}