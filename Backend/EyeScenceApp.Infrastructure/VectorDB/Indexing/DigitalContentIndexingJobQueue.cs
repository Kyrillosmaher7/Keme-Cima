
using System.Threading.Channels;
using EyeScenceApp.Application.Commen;


namespace EyeScenceApp.Infrastructure.VectorDb.Indexing
{
    public sealed class DigitalContentIndexingJobQueue : IDigitalContentIndexingJobQueue
    {
        private readonly Channel<bool> _queue;
        private readonly object _lock = new();

        private bool _isQueuedOrRunning;

        public DigitalContentIndexingJobQueue()
        {
            _queue = Channel.CreateBounded<bool>(
                new BoundedChannelOptions(1)
                {
                    FullMode = BoundedChannelFullMode.Wait,
                    SingleReader = true,
                    SingleWriter = false
                });
        }
        public bool IsQueuedOrRunning
        {
            get
            {
                lock (_lock)
                {
                    return _isQueuedOrRunning;
                }
            }
        }
        public bool TryQueueIndexing()
        {
            lock (_lock)
            {
                if (_isQueuedOrRunning)
                    return false;

                if (!_queue.Writer.TryWrite(true))
                    return false;

                _isQueuedOrRunning = true;

                return true;
            }
        }

        public async ValueTask<bool> DequeueAsync(
            CancellationToken cancellationToken)
        {
            return await _queue.Reader.ReadAsync(cancellationToken);
        }

        public void Release()
        {
            lock (_lock)
            {
                _isQueuedOrRunning = false;
            }
        }
    }
}
