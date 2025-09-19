using backend.Helpers;
using FluentAssertions;

namespace tests;
public class CacheHelperTests
{
    [Fact]
    public void CreateCacheKey_ShouldReturnSameKeyForSameFilesRegardlessOfOrder()
    {
        // Arrange
        var files1 = new[] { "b.txt", "a.txt", "c.txt" };
        var files2 = new[] { "c.txt", "b.txt", "a.txt" };

        // Act
        var key1 = CacheHelper.CreateCacheKey(files1);
        var key2 = CacheHelper.CreateCacheKey(files2);

        // Assert
        key1.Should().Be(key2);
    }

    [Fact]
    public void CreateCacheKey_ShouldReturnDifferentKeysForDifferentFiles()
    {
        // Arrange
        var files1 = new[] { "a.txt", "b.txt" };
        var files2 = new[] { "a.txt", "c.txt" };

        // Act
        var key1 = CacheHelper.CreateCacheKey(files1);
        var key2 = CacheHelper.CreateCacheKey(files2);

        // Assert
        key1.Should().NotBe(key2);
    }

    [Fact]
    public void CreateCacheKey_ShouldProduceConsistentLengthKey()
    {
        // Arrange
        var files = new[] { "file1.txt", "file2.txt" };

        // Act
        var key = CacheHelper.CreateCacheKey(files);

        // Assert
        // MD5 hash produces 16 bytes -> 32 hex characters
        key.Length.Should().Be(32);
    }
}
