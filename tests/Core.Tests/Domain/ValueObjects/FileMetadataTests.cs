using Domain.ValueObjects;
using FluentAssertions;

namespace Core.Tests.Domain.ValueObjects;

public class FileMetadataTests
{
    [Fact]
    public void Constructor_ShouldCreate_WhenValid()
    {
        var meta = new FileMetadata("document.pdf", "application/pdf", 1024);

        meta.FileName.Should().Be("document.pdf");
        meta.ContentType.Should().Be("application/pdf");
        meta.SizeBytes.Should().Be(1024);
        meta.Extension.Should().Be(".pdf");
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Constructor_ShouldThrow_WhenFileNameEmpty(string? fileName)
    {
        Action act = () => new FileMetadata(fileName!, "text/plain", 100);
        act.Should().Throw<ArgumentException>().WithMessage("*File name cannot be empty*");
    }

    [Fact]
    public void Constructor_ShouldThrow_WhenFileNameTooLong()
    {
        var longName = new string('a', 256) + ".txt";
        Action act = () => new FileMetadata(longName, "text/plain", 100);
        act.Should().Throw<ArgumentException>().WithMessage("*exceed 255*");
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Constructor_ShouldThrow_WhenContentTypeEmpty(string? contentType)
    {
        Action act = () => new FileMetadata("file.txt", contentType!, 100);
        act.Should().Throw<ArgumentException>().WithMessage("*Content type cannot be empty*");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_ShouldThrow_WhenSizeNotPositive(long size)
    {
        Action act = () => new FileMetadata("file.txt", "text/plain", size);
        act.Should().Throw<ArgumentException>().WithMessage("*File size must be positive*");
    }

    [Fact]
    public void Constructor_ShouldThrow_WhenSizeExceedsLimit()
    {
        var tooBig = FileMetadata.MaxSizeBytes + 1;
        Action act = () => new FileMetadata("file.txt", "text/plain", tooBig);
        act.Should().Throw<ArgumentException>().WithMessage("*exceed 10 MB*");
    }

    [Fact]
    public void Constructor_ShouldNormalizeContentType()
    {
        var meta = new FileMetadata("file.pdf", "  APPLICATION/PDF  ", 1024);
        meta.ContentType.Should().Be("application/pdf");
    }

    [Fact]
    public void Constructor_ShouldSanitizeFileName()
    {
        var meta = new FileMetadata("bad<>file|name.txt", "text/plain", 100);
        meta.FileName.Should().NotContain("<");
        meta.FileName.Should().NotContain(">");
        meta.FileName.Should().NotContain("|");
    }

    [Theory]
    [InlineData("image/png")]
    [InlineData("image/jpeg")]
    [InlineData("image/webp")]
    public void IsImage_ShouldReturnTrue_ForImageContentTypes(string contentType)
    {
        var meta = new FileMetadata("photo.jpg", contentType, 1024);
        meta.IsImage.Should().BeTrue();
    }

    [Fact]
    public void IsImage_ShouldReturnFalse_ForNonImageContentType()
    {
        var meta = new FileMetadata("doc.pdf", "application/pdf", 1024);
        meta.IsImage.Should().BeFalse();
    }

    [Theory]
    [InlineData("application/pdf")]
    [InlineData("text/plain")]
    [InlineData("application/vnd.openxmlformats-officedocument.wordprocessingml.document")]
    [InlineData("application/msword")]
    public void IsDocument_ShouldReturnTrue_ForDocumentContentTypes(string contentType)
    {
        var meta = new FileMetadata("doc", contentType, 1024);
        meta.IsDocument.Should().BeTrue();
    }

    [Fact]
    public void IsDocument_ShouldReturnFalse_ForImageContentType()
    {
        var meta = new FileMetadata("photo.png", "image/png", 1024);
        meta.IsDocument.Should().BeFalse();
    }

    [Fact]
    public void Equality_ShouldReturnTrue_WhenSameValues()
    {
        var meta1 = new FileMetadata("doc.pdf", "application/pdf", 1024);
        var meta2 = new FileMetadata("doc.pdf", "application/pdf", 1024);

        meta1.Equals(meta2).Should().BeTrue();
        (meta1 == meta2).Should().BeTrue();
    }

    [Fact]
    public void Equality_ShouldReturnFalse_WhenSizeDifferent()
    {
        var meta1 = new FileMetadata("doc.pdf", "application/pdf", 1024);
        var meta2 = new FileMetadata("doc.pdf", "application/pdf", 2048);

        meta1.Equals(meta2).Should().BeFalse();
    }
}
