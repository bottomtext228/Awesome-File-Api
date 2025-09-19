
using Microsoft.Extensions.Options;
using FluentAssertions;
using backend.Options;
using backend.Helpers;
using backend.Interfaces;

namespace tests;
public class FileHelperTests : IDisposable
{
    private readonly string _tempDir;
    private readonly IFileHelper _fileHelper;

    public FileHelperTests()
    {
        // Create a temporary directory for tests
        _tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(_tempDir);

        var options = Options.Create(new FilesOptions
        {
            FilesDirectory = _tempDir
        });

        _fileHelper = new FileHelper(options);
    }

    [Fact]
    public void GetAllFiles_ShouldReturnAllFilesSorted()
    {
        // Arrange
        File.WriteAllText(Path.Combine(_tempDir, "b.txt"), "b");
        File.WriteAllText(Path.Combine(_tempDir, "a.txt"), "a");

        // Act
        var result = _fileHelper.GetAllFiles();

        // Assert
        result.Should().BeEquivalentTo(["a.txt", "b.txt"], options => options.WithStrictOrdering());
    }

    [Fact]
    public void GetFilePath_ShouldReturnFullPath()
    {
        // Act
        var result = _fileHelper.GetFilePath("file.txt");

        // Assert
        result.Should().Be(Path.Combine(_tempDir, "file.txt"));
    }

    [Fact]
    public void GetMissingFiles_ShouldReturnMissingFiles()
    {
        // Arrange
        File.WriteAllText(Path.Combine(_tempDir, "existing.txt"), "data");

        var files = new[] { "existing.txt", "missing.txt" };

        // Act
        var missing = _fileHelper.GetMissingFiles(files);

        // Assert
        missing.Should().ContainSingle().Which.Should().Be("missing.txt");
    }

    [Fact]
    public void GetDuplicateFiles_ShouldReturnDuplicatesOnce()
    {
        // Arrange
        var files = new[] { "a.txt", "b.txt", "a.txt", "c.txt", "b.txt" };

        // Act
        var duplicates = _fileHelper.GetDuplicateFiles(files);

        // Assert
        duplicates.Should().BeEquivalentTo(["a.txt", "b.txt"]);
    }

    public void Dispose()
    {
        // Cleanup temp folder
        if (Directory.Exists(_tempDir))
            Directory.Delete(_tempDir, recursive: true);
    }
}
