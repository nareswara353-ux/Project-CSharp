using Application.Common;
using FluentAssertions;

namespace Core.Tests.Application.Common;

public class GuidExtensionsTests
{
    [Fact]
    public void IsEmpty_ShouldReturnTrue_ForEmptyGuid()
    {
        Guid.Empty.IsEmpty().Should().BeTrue();
    }

    [Fact]
    public void IsEmpty_ShouldReturnFalse_ForValidGuid()
    {
        Guid.NewGuid().IsEmpty().Should().BeFalse();
    }

    [Fact]
    public void IsNotEmpty_ShouldReturnTrue_ForValidGuid()
    {
        Guid.NewGuid().IsNotEmpty().Should().BeTrue();
    }

    [Fact]
    public void IsNotEmpty_ShouldReturnFalse_ForEmptyGuid()
    {
        Guid.Empty.IsNotEmpty().Should().BeFalse();
    }

    [Fact]
    public void ToShortString_ShouldReturnEightCharacters()
    {
        var guid = Guid.NewGuid();

        var shortStr = guid.ToShortString();

        shortStr.Should().HaveLength(8);
    }

    [Fact]
    public void ToShortString_ShouldReturnFirstEightCharsOfNFormat()
    {
        var guid = Guid.Parse("12345678-1234-1234-1234-123456789012");

        var shortStr = guid.ToShortString();

        shortStr.Should().Be("12345678");
    }

    [Fact]
    public void ToNullableGuid_ShouldReturnGuid_WhenInputValid()
    {
        var guid = Guid.NewGuid();

        var result = guid.ToString().ToNullableGuid();

        result.Should().Be(guid);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("not-a-guid")]
    [InlineData(null)]
    public void ToNullableGuid_ShouldReturnNull_WhenInputInvalid(string? input)
    {
        input.ToNullableGuid().Should().BeNull();
    }
}
