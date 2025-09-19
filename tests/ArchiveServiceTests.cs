using Moq;
using FluentAssertions;
using backend.Models;
using backend.Interfaces;
using Microsoft.Extensions.Logging;
using backend.Services;
using Microsoft.Extensions.Options;
using backend.Options;

namespace tests;
public class ArchiveServiceTests
{
    private readonly Mock<IArchiveTaskRegistry> _mockRegistry;
    private readonly Mock<IArchiveTaskQueue> _mockQueue;
    private readonly Mock<ILogger<ArchiveService>> _mockLogger;
    private readonly Mock<IFileHelper> _mockFileHelper;
    private readonly IOptions<FilesOptions> _filesOptions;

    public ArchiveServiceTests()
    {
        _mockRegistry = new Mock<IArchiveTaskRegistry>();
        _mockQueue = new Mock<IArchiveTaskQueue>();
        _mockLogger = new Mock<ILogger<ArchiveService>>();
        _mockFileHelper = new Mock<IFileHelper>();
        _filesOptions = Options.Create(new FilesOptions
        {
            FilesDirectory = Path.GetTempPath(),
            ArchiveDirectory = Path.GetTempPath()
        });
    }

    [Fact]
    public async Task CreateArchiveTaskAsync_ShouldReturnError_WhenNoFilesProvided()
    {
        // Arrange
        var service = new ArchiveService(_mockLogger.Object, _filesOptions, _mockQueue.Object, _mockRegistry.Object, _mockFileHelper.Object);

        // Act
        var result = await service.CreateArchiveTaskAsync([]);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Contain("File.BadRequest");
    }

    [Fact]
    public async Task CreateArchiveTaskAsync_ShouldReturnError_WhenDuplicateFilesProvided()
    {
        // Arrange
        var files = new[] { "file1.txt", "file1.txt" };
        _mockFileHelper.Setup(f => f.GetDuplicateFiles(It.IsAny<IEnumerable<string>>()))
            .Returns(new List<string> { "file1.txt" });
        _mockFileHelper.Setup(f => f.GetMissingFiles(It.IsAny<IEnumerable<string>>()))
            .Returns([]);
        var service = new ArchiveService(_mockLogger.Object, _filesOptions, _mockQueue.Object, _mockRegistry.Object, _mockFileHelper.Object);

        // Act
        var result = await service.CreateArchiveTaskAsync(files);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Contain("File.BadRequest");
    }

    [Fact]
    public void GetArchiveTask_ShouldReturnError_WhenNonExistedIdProvided()
    {
        // Arrange
        var id = Guid.NewGuid();
        var service = new ArchiveService(_mockLogger.Object, _filesOptions, _mockQueue.Object, _mockRegistry.Object, _mockFileHelper.Object);

        // Act
        var result = service.GetArchiveTaskStatus(id);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Contain("ArchiveTask.NotFound");
    }

    [Fact]
    public async Task CreateArchiveTaskAsync_ShouldReturnNewTaskId_WhenValidFiles()
    {
        // Arrange
        var files = new[] { "file1.txt" };
        _mockFileHelper.Setup(f => f.GetDuplicateFiles(It.IsAny<IEnumerable<string>>()))
            .Returns([]);
        _mockFileHelper.Setup(f => f.GetMissingFiles(It.IsAny<IEnumerable<string>>()))
            .Returns([]);

        var task = new ArchiveTaskInfo
        {
            Id = Guid.NewGuid(),
            FileNames = files.ToList(),
            CacheKey = "cache123",
            ArchiveName = "cache123.zip",
            Status = ArchiveStatus.Pending
        };

        _mockRegistry.Setup(r => r.AddTask(It.IsAny<IEnumerable<string>>(), It.IsAny<string>(), It.IsAny<string>()))
            .Returns(task);

        var service = new ArchiveService(_mockLogger.Object, _filesOptions, _mockQueue.Object, _mockRegistry.Object, _mockFileHelper.Object);


        // Act
        var result = await service.CreateArchiveTaskAsync(files);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(task.Id);
        _mockQueue.Verify(q => q.QueueAsync(task.Id, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateArchiveTaskAsync_ShouldReturnExistingTaskId_WhenAlreadyCached()
    {
        // Arrange
        var input = new[] { "file1.txt", "file2.txt" };
        ArchiveTaskInfo? existingTask = new ArchiveTaskInfo
        {
            Id = Guid.NewGuid(),
            FileNames = [.. input],
            Status = ArchiveStatus.Done,
            CacheKey = "cache",
            ArchiveName = "name"
        };

        _mockRegistry.Setup(r => r.TryGetTaskByCacheKey(It.IsAny<string>(), out existingTask))
                     .Returns(true);

        _mockFileHelper.Setup(e => e.GetDuplicateFiles(It.IsAny<IEnumerable<string>>()))
            .Returns([]);
        _mockFileHelper.Setup(e => e.GetMissingFiles(It.IsAny<IEnumerable<string>>()))
            .Returns([]);

        var service = new ArchiveService(_mockLogger.Object, _filesOptions, _mockQueue.Object, _mockRegistry.Object, _mockFileHelper.Object);

        // Act
        var result = await service.CreateArchiveTaskAsync(input);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(existingTask.Id);
    }


    [Fact]
    public void GetArchiveTaskStatus_ShouldReturnNotFound_WhenTaskMissing()
    {
        // Arrange
        _mockRegistry.Setup(r => r.TryGetTask(It.IsAny<Guid>(), out It.Ref<ArchiveTaskInfo?>.IsAny))
            .Returns(false);
        var service = new ArchiveService(_mockLogger.Object, _filesOptions, _mockQueue.Object, _mockRegistry.Object, _mockFileHelper.Object);


        // Act
        var result = service.GetArchiveTaskStatus(Guid.NewGuid());

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Contain("ArchiveTask.NotFound");
    }

    [Fact]
    public void GetArchiveStreamAsync_ShouldReturnNotFound_WhenTaskMissing()
    {
        // Arrange
        _mockRegistry.Setup(r => r.TryGetTask(It.IsAny<Guid>(), out It.Ref<ArchiveTaskInfo?>.IsAny))
            .Returns(false);
        var service = new ArchiveService(_mockLogger.Object, _filesOptions, _mockQueue.Object, _mockRegistry.Object, _mockFileHelper.Object);


        // Act
        var result = service.GetArchiveStreamAsync(Guid.NewGuid());

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Contain("ArchiveTask.NotFound");
    }
}
