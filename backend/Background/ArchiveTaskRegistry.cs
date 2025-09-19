
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using backend.Interfaces;
using backend.Models;

namespace backend.Background
{
    public class ArchiveTaskRegistry : IArchiveTaskRegistry
    {
        private readonly ConcurrentDictionary<Guid, ArchiveTaskInfo> _tasks = new();

        public ArchiveTaskInfo AddTask(IEnumerable<string> fileNames, string cacheKey, string archiveName)
        {
            var task = new ArchiveTaskInfo
            {
                Id = Guid.NewGuid(),
                FileNames = fileNames.ToList(),
                Status = ArchiveStatus.Pending,
                CacheKey = cacheKey,
                ArchiveName = archiveName
            };
            _tasks[task.Id] = task;
            return task;
        }

        public bool TryGetTask(Guid id, [NotNullWhen(returnValue: true)] out ArchiveTaskInfo? task) => _tasks.TryGetValue(id, out task);
        public bool TryGetTaskByCacheKey(string cacheKey, [NotNullWhen(returnValue: true)] out ArchiveTaskInfo? task)
        {
            task = _tasks.Values.FirstOrDefault(e => e.CacheKey == cacheKey);
            return task is not null;
        }
    }
}