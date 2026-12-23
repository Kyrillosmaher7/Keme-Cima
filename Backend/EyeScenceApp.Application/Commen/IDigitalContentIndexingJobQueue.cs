
namespace EyeScenceApp.Application.Commen
{
    public interface IDigitalContentIndexingJobQueue
    {
        bool IsQueuedOrRunning { get; }

        bool TryQueueIndexing();

        ValueTask<bool> DequeueAsync(CancellationToken cancellationToken);

        void Release();
    }
}
