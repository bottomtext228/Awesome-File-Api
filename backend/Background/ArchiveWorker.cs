using System.IO.Compression;
using backend.Interfaces;
using backend.Models;
using backend.Options;
using Microsoft.Extensions.Options;

namespace backend.Background
{
    public class ArchiveWorker : BackgroundService
    {
        private readonly ILogger<ArchiveWorker> _logger;
        private readonly IArchiveTaskQueue _archiveTaskQueue;
        private readonly string _filesDirectory;
        private readonly string _archivesDirectory;
        private readonly IArchiveTaskRegistry _registry;
        public ArchiveWorker(ILogger<ArchiveWorker> logger, IArchiveTaskQueue archiveTaskQueue, IOptions<FilesOptions> options, IArchiveTaskRegistry registry)
        {
            _logger = logger;
            _archiveTaskQueue = archiveTaskQueue;
            _filesDirectory = options.Value.FilesDirectory;
            _archivesDirectory = options.Value.ArchiveDirectory;
            _registry = registry;
        }
        protected async override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("ArchiveWorker started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                var taskId = await _archiveTaskQueue.DequeueAsync(stoppingToken);

                if (!_registry.TryGetTask(taskId, out var info)) continue;

                try
                {
                    _logger.LogInformation("Started ArchiveTask with ID {ArchiveTaskId} and files count {FilesCount}", info.Id, info.FileNames.Count);
                    info.Status = ArchiveStatus.Running;

                    string archiveName = $"{info.CacheKey}.zip";
                    string outPath = Path.Combine(_archivesDirectory, archiveName);


                    if (!File.Exists(outPath)) // should check if it is already created from the previous program run or just overwrite it?
                    {
                        using var zip = ZipFile.Open(outPath, ZipArchiveMode.Create);


                        foreach (var file in info.FileNames)
                        {
                            string fullFileName = Path.Combine(_filesDirectory, file);
                            if (File.Exists(fullFileName))
                            {
                                zip.CreateEntryFromFile(fullFileName, file, CompressionLevel.Optimal);
                            }
                        }
                    }

                    info.Status = ArchiveStatus.Done;
                    _logger.LogInformation("Finished ArchiveTask with ID {ArchiveTaskId}", info.Id);
                }
                catch (Exception ex)
                {
                    info.Status = ArchiveStatus.Error;
                    _logger.LogError("Error when running ArchiveTask with ID {ArchiveTaskId}. Detail: {ExceptionDetail}", info.Id, ex.Message);
                }

            }

            _logger.LogInformation("ArchiveWorker stopped.");

        }
    }
}