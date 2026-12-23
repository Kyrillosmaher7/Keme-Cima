using EyeScenceApp.Application.DTOs.DigitalContent;

namespace EyeScenceApp.Application.Commen
{
    public interface IDigitalContentEmbeddingDataReader
    {
        Task<List<DigitalContentEmbeddingData>> GetBatchAsync(
            Guid? lastProcessedId,
            int batchSize,
            CancellationToken cancellationToken = default);
    }

}