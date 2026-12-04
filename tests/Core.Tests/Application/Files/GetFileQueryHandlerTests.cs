using System.Text;
using Application.Common;
using Application.Files;
using FluentAssertions;
using Moq;

namespace Core.Tests.Application.Files;

public class GetFileQueryHandlerTests
{
    private readonly Mock<IFileStorage> _storage = new();
    private readonly GetFileQueryHandler _handler;

    public GetFileQueryHandlerTests()
    {
        _handler = new GetFileQueryHandler(_storage.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnFile_WhenFound()
    {
        var fileId = "abc123.txt";
        var metadata = new StoredFileInfo(fileId, "greeting.txt", "text/plain", 10, DateTime.UtcNow, "Local");
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes("hello"));

        _storage.Setup(s => s.GetMetadataAsync(fileId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(metadata);
        _storage.Setup(s => s.DownloadAsync(fileId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(stream);

        var result = await _handler.Handle(new GetFileQuery { FileId = fileId }, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Metadata.FileName.Should().Be("greeting.txt");
        result.Value.Content.Should().NotBeNull();
    }

    [Fact]
    public async Task Handle_ShouldReturnNotFound_WhenMetadataMissing()
    {
        var fileId = "missing.txt";

        _storage.Setup(s => s.GetMetadataAsync(fileId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((StoredFileInfo?)null);

        var result = await _handler.Handle(new GetFileQuery { FileId = fileId }, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
    }

    [Fact]
    public async Task Handle_ShouldReturnNotFound_WhenStreamMissing()
    {
        var fileId = "abc123.txt";
        var metadata = new StoredFileInfo(fileId, "greeting.txt", "text/plain", 10, DateTime.UtcNow, "Local");

        _storage.Setup(s => s.GetMetadataAsync(fileId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(metadata);
        _storage.Setup(s => s.DownloadAsync(fileId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Stream?)null);

        var result = await _handler.Handle(new GetFileQuery { FileId = fileId }, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenStorageThrows()
    {
        var fileId = "abc123.txt";
        _storage.Setup(s => s.GetMetadataAsync(fileId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("storage failure"));

        var result = await _handler.Handle(new GetFileQuery { FileId = fileId }, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("GET_FAILED");
    }
}
