namespace backend.Interfaces
{
    public interface IArchiveTaskQueue
    {
        ValueTask QueueAsync(Guid id, CancellationToken cancellationToken);
        ValueTask<Guid> DequeueAsync(CancellationToken cancellationToken);
    }
}