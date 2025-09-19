
using System.Diagnostics.CodeAnalysis;
using backend.Models;

namespace backend.Interfaces
{
    public interface IArchiveTaskRegistry
    {
        ArchiveTaskInfo AddTask(IEnumerable<string> fileNames, string cacheKey, string archiveName);
        bool TryGetTask(Guid id, [NotNullWhen(returnValue: true)] out ArchiveTaskInfo? task);
        bool TryGetTaskByCacheKey(string cacheKey, [NotNullWhen(returnValue: true)] out ArchiveTaskInfo? task);
    }
}