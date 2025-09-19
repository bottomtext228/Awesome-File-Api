using backend.Models;
using backend.Results;

namespace backend.Interfaces
{
    public interface IArchiveService
    {
        List<string> GetAllFiles();
        Task<Result<Guid>> CreateArchiveTaskAsync(IEnumerable<string> fileNames, CancellationToken cancellationToken = default);
        Result<ArchiveStatus> GetArchiveTaskStatus(Guid id);
        Result<FileStream> GetArchiveStreamAsync(Guid id);
    }
}