using System.Text;
using FluentAssertions;
using Infrastructure.Storage;

namespace Core.Tests.Infrastructure.Storage;

public class NoOpFileStorageTests
{
    private readonly NoOpFileStorage _storage = new();

    [Fact]
    public async Task UploadAsync_ShouldThrow()
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes("content"));

        Func<Task> act = async () => await _storage.UploadAsync(stream, "test.txt", "text/plain");

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*File storage is disabled*");
    }

    [Fact]
    public async Task DownloadAsync_ShouldThrow()
    {
        Func<Task> act = async () => await _storage.DownloadAsync("any-id");
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*File storage is disabled*");
    }

    [Fact]
    public async Task DeleteAsync_ShouldThrow()
    {
        Func<Task> act = async () => await _storage.DeleteAsync("any-id");
        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task GetMetadataAsync_ShouldThrow()
    {
        Func<Task> act = async () => await _storage.GetMetadataAsync("any-id");
        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task ExistsAsync_ShouldThrow()
    {
        Func<Task> act = async () => await _storage.ExistsAsync("any-id");
        await act.Should().ThrowAsync<InvalidOperationException>();
    }
}
