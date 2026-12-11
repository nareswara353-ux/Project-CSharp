using Domain.ValueObjects;
using FluentAssertions;

namespace Core.Tests.Domain.ValueObjects;

public class PhoneNumberTests
{
    [Theory]
    [InlineData("+6281234567890")]
    [InlineData("+12025550123")]
    [InlineData("+447911123456")]
    public void Create_ShouldAccept_ValidE164(string input)
    {
        var phone = PhoneNumber.Create(input);
        phone.Value.Should().Be(input);
    }

    [Theory]
    [InlineData("+62 812-3456-7890")]
    [InlineData("+62 (812) 3456.7890")]
    [InlineData("6281234567890")]
    public void Create_ShouldNormalize_WhenFormatted(string input)
    {
        var phone = PhoneNumber.Create(input);
        phone.Value.Should().StartWith("+");
        phone.Value.Should().NotContain(" ");
        phone.Value.Should().NotContain("-");
        phone.Value.Should().NotContain("(");
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Create_ShouldThrow_WhenEmpty(string? input)
    {
        Action act = () => PhoneNumber.Create(input!);
        act.Should().Throw<ArgumentException>().WithMessage("*cannot be empty*");
    }

    [Theory]
    [InlineData("+12")]               // too short
    [InlineData("+1234567890123456")] // too long
    [InlineData("+0123456789")]       // starts with 0
    public void Create_ShouldThrow_WhenInvalidFormat(string input)
    {
        Action act = () => PhoneNumber.Create(input);
        act.Should().Throw<ArgumentException>().WithMessage("*E.164*");
    }

    [Fact]
    public void TryCreate_ShouldReturnTrue_WhenValid()
    {
        var success = PhoneNumber.TryCreate("+6281234567890", out var phone);
        success.Should().BeTrue();
        phone.Should().NotBeNull();
    }

    [Fact]
    public void TryCreate_ShouldReturnFalse_WhenInvalid()
    {
        var success = PhoneNumber.TryCreate("invalid", out var phone);
        success.Should().BeFalse();
        phone.Should().BeNull();
    }
}
