using Application.Common;
using FluentAssertions;

namespace Core.Tests.Application.Common;

public class StringExtensionsTests
{
    [Theory]
    [InlineData("Test@Example.COM", "test@example.com")]
    [InlineData("  User@Domain.ORG  ", "user@domain.org")]
    [InlineData("ALREADY@LOWERCASE.COM", "already@lowercase.com")]
    public void NormalizeEmail_ShouldTrimAndLowercase(string input, string expected)
    {
        input.NormalizeEmail().Should().Be(expected);
    }

    [Theory]
    [InlineData("JohnDoe", "johndoe")]
    [InlineData("  JaneSmith  ", "janesmith")]
    [InlineData("USERNAME123", "username123")]
    public void NormalizeUsername_ShouldTrimAndLowercase(string input, string expected)
    {
        input.NormalizeUsername().Should().Be(expected);
    }

    [Fact]
    public void Truncate_ShouldReturnOriginal_WhenShorterThanMaxLength()
    {
        "hello".Truncate(10).Should().Be("hello");
    }

    [Fact]
    public void Truncate_ShouldReturnOriginal_WhenExactlyMaxLength()
    {
        "hello".Truncate(5).Should().Be("hello");
    }

    [Fact]
    public void Truncate_ShouldCutString_WhenLongerThanMaxLength()
    {
        "hello world".Truncate(5).Should().Be("hello");
    }

    [Fact]
    public void Truncate_ShouldReturnEmpty_WhenMaxLengthZero()
    {
        "hello".Truncate(0).Should().Be(string.Empty);
    }

    [Fact]
    public void Truncate_ShouldReturnEmptyString_WhenInputEmpty()
    {
        string.Empty.Truncate(10).Should().Be(string.Empty);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    [InlineData(null)]
    public void NullIfWhiteSpace_ShouldReturnNull_WhenEmptyOrNull(string? input)
    {
        input.NullIfWhiteSpace().Should().BeNull();
    }

    [Fact]
    public void NullIfWhiteSpace_ShouldReturnTrimmedValue_WhenNotBlank()
    {
        "  hello  ".NullIfWhiteSpace().Should().Be("hello");
    }
}
