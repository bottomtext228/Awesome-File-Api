
using backend.Errors;
using backend.Interfaces;
using backend.Background;
using Microsoft.Extensions.Options;
using backend.Options;
using backend.Models;
using System.Security.Cryptography;
using System.Text;
using backend.Results;
using backend.Helpers;

namespace backend.Services
{
    /// <summary>
    /// Service focused on archive business logic for usage in a controller
    /// </summary>
    public class ArchiveService : IArchiveService
    {
        private readonly ILogger<ArchiveService> _logger;
        private readonly string _filesDirectory;
        private readonly string _archivesDirectory;
        private readonly IArchiveTaskQueue _queue;
        private readonly IArchiveTaskRegistry _registry;
        private readonly IFileHelper _fileHelper;
        public ArchiveService(
            ILogger<ArchiveService> logger,
            IOptions<FilesOptions> options,
            IArchiveTaskQueue queue,
            IArchiveTaskRegistry registry,
            IFileHelper fileHelper
        )
        {
            _logger = logger;
            _filesDirectory = options.Value.FilesDirectory;
            _archivesDirectory = options.Value.ArchiveDirectory;
            _queue = queue;
            _registry = registry;
            _fileHelper = fileHelper;
        }

        public List<string> GetAllFiles()
        {
            return _fileHelper.GetAllFiles();
        }

        public async Task<Result<Guid>> CreateArchiveTaskAsync(IEnumerable<string> fileNames, CancellationToken cancellationToken = default)
        {
            if (!fileNames.Any())
            {
                return FileErrors.NoFiles();
            }

            var duplicateFiles = _fileHelper.GetDuplicateFiles(fileNames);
            if (duplicateFiles.Count != 0)
            {
                return FileErrors.DuplicateFiles(fileNames);
            }
            
            var missingFiles = _fileHelper.GetMissingFiles(fileNames);

            if (missingFiles.Count != 0)
            {
                return FileErrors.NotFound(missingFiles);
            }


            // check if archive already created and cached
            string cacheKey = CacheHelper.CreateCacheKey(fileNames);
            if (_registry.TryGetTaskByCacheKey(cacheKey, out var existingTask) && existingTask.Status == ArchiveStatus.Done)
            {
                return existingTask.Id;
            }

            // create new archive task...
            string archiveName = $"{cacheKey}.zip";
            var taskInfo = _registry.AddTask(fileNames, cacheKey, archiveName);
            await _queue.QueueAsync(taskInfo.Id, cancellationToken);
            _logger.LogInformation("Created Archive task with ID {ArchiveTaskId} and Cache key {Cachekey}", taskInfo.Id, taskInfo.CacheKey);

            return taskInfo.Id;
        }

        public Result<ArchiveStatus> GetArchiveTaskStatus(Guid id)
        {
            if (!_registry.TryGetTask(id, out var task))
                return ArchiveTaskErrors.NotFound(id);

            return task.Status;
        }

        public Result<FileStream> GetArchiveStreamAsync(Guid id)
        {
            if (!_registry.TryGetTask(id, out var task))
                return ArchiveTaskErrors.NotFound(id);

            if (task.Status != ArchiveStatus.Done)
                return ArchiveTaskErrors.NotReady(id);

            string path = Path.Combine(_archivesDirectory, task.ArchiveName);

            if (!File.Exists(path))
                return ArchiveTaskErrors.NotFound(id);

            var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, useAsync: true);
            return stream;
        }
    }
}