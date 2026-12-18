using FluentAssertions;
using Infrastructure.Security;

namespace Core.Tests.Infrastructure.Security;

public class BCryptPasswordHasherTests
{
    private readonly BCryptPasswordHasher _hasher = new();

    [Fact]
    public void Hash_ShouldProduceDifferentHash_ForSamePassword()
    {
        var hash1 = _hasher.Hash("Password123");
        var hash2 = _hasher.Hash("Password123");

        hash1.Should().NotBe("Password123");
        hash1.Should().NotBe(hash2); // BCrypt uses random salt
    }

    [Fact]
    public void Verify_ShouldReturnTrue_WhenPasswordMatches()
    {
        var hash = _hasher.Hash("Password123");

        var result = _hasher.Verify("Password123", hash);

        result.Should().BeTrue();
    }

    [Fact]
    public void Verify_ShouldReturnFalse_WhenPasswordWrong()
    {
        var hash = _hasher.Hash("Password123");

        var result = _hasher.Verify("WrongPassword", hash);

        result.Should().BeFalse();
    }

    [Fact]
    public void Verify_ShouldReturnFalse_WhenHashInvalid()
    {
        var result = _hasher.Verify("Password123", "not-a-valid-hash");
        result.Should().BeFalse();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Hash_ShouldThrow_WhenPasswordEmpty(string? password)
    {
        Action act = () => _hasher.Hash(password!);
        act.Should().Throw<ArgumentException>();
    }
}
