using Application.Files;
using FluentAssertions;
using Moq;

namespace Core.Tests.Application.Files;

public class DeleteFileCommandHandlerTests
{
    private readonly Mock<IFileStorage> _storage = new();
    private readonly DeleteFileCommandHandler _handler;

    public DeleteFileCommandHandlerTests()
    {
        _handler = new DeleteFileCommandHandler(_storage.Object);
    }

    [Fact]
    public async Task Handle_ShouldDeleteFile_WhenFound()
    {
        var fileId = "abc123.txt";
        _storage.Setup(s => s.DeleteAsync(fileId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _handler.Handle(new DeleteFileCommand { FileId = fileId }, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        _storage.Verify(s => s.DeleteAsync(fileId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldReturnNotFound_WhenFileMissing()
    {
        var fileId = "missing.txt";
        _storage.Setup(s => s.DeleteAsync(fileId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _handler.Handle(new DeleteFileCommand { FileId = fileId }, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenStorageThrows()
    {
        var fileId = "abc123.txt";
        _storage.Setup(s => s.DeleteAsync(fileId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("storage failure"));

        var result = await _handler.Handle(new DeleteFileCommand { FileId = fileId }, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("DELETE_FAILED");
    }
}
