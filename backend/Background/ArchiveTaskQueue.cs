using System.Threading.Channels;
using backend.Interfaces;

namespace backend.Background
{
    public class ArchiveTaskQueue : IArchiveTaskQueue
    {
        private readonly Channel<Guid> _queue;
        public ArchiveTaskQueue(int capacity = 100)
        {
            var options = new BoundedChannelOptions(capacity)
            {
                FullMode = BoundedChannelFullMode.Wait
            };
            _queue = Channel.CreateBounded<Guid>(options);
        }

        public async ValueTask QueueAsync(Guid id, CancellationToken cancellationToken)
        {
            if (id == Guid.Empty)
                throw new ArgumentException("ID cannot be empty");

            await _queue.Writer.WriteAsync(id, cancellationToken);
        }

        public async ValueTask<Guid> DequeueAsync(CancellationToken cancellationToken)
        {
            return await _queue.Reader.ReadAsync(cancellationToken);
        }
    }
}