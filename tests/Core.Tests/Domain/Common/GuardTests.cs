using Domain.Common;
using FluentAssertions;

namespace Core.Tests.Domain.Common;

public class GuardTests
{
    [Fact]
    public void AgainstNull_ShouldThrow_WhenValueNull()
    {
        Action act = () => Guard.AgainstNull(null, "param");
        act.Should().Throw<ArgumentNullException>().WithParameterName("param");
    }

    [Fact]
    public void AgainstNull_ShouldPass_WhenValueNotNull()
    {
        Action act = () => Guard.AgainstNull("value", "param");
        act.Should().NotThrow();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void AgainstNullOrWhiteSpace_ShouldThrow_WhenInvalid(string? value)
    {
        Action act = () => Guard.AgainstNullOrWhiteSpace(value, "param");
        act.Should().Throw<ArgumentException>().WithParameterName("param");
    }

    [Fact]
    public void AgainstNullOrWhiteSpace_ShouldPass_WhenValid()
    {
        Action act = () => Guard.AgainstNullOrWhiteSpace("hello", "param");
        act.Should().NotThrow();
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-0.01)]
    public void AgainstNegative_Decimal_ShouldThrow_WhenNegative(decimal value)
    {
        Action act = () => Guard.AgainstNegative(value, "param");
        act.Should().Throw<ArgumentException>().WithParameterName("param");
    }

    [Fact]
    public void AgainstNegative_Decimal_ShouldPass_WhenZeroOrPositive()
    {
        Action act = () => Guard.AgainstNegative(0m, "param");
        act.Should().NotThrow();
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-100)]
    public void AgainstNegative_Int_ShouldThrow_WhenNegative(int value)
    {
        Action act = () => Guard.AgainstNegative(value, "param");
        act.Should().Throw<ArgumentException>().WithParameterName("param");
    }

    [Fact]
    public void AgainstNegative_Int_ShouldPass_WhenZeroOrPositive()
    {
        Action act = () => Guard.AgainstNegative(0, "param");
        act.Should().NotThrow();
    }

    [Fact]
    public void AgainstEmptyGuid_ShouldThrow_WhenEmpty()
    {
        Action act = () => Guard.AgainstEmptyGuid(Guid.Empty, "param");
        act.Should().Throw<ArgumentException>().WithParameterName("param");
    }

    [Fact]
    public void AgainstEmptyGuid_ShouldPass_WhenValidGuid()
    {
        Action act = () => Guard.AgainstEmptyGuid(Guid.NewGuid(), "param");
        act.Should().NotThrow();
    }

    [Theory]
    [InlineData(0, 1, 10)]
    [InlineData(11, 1, 10)]
    [InlineData(-1, 0, 100)]
    public void AgainstOutOfRange_ShouldThrow_WhenOutOfRange(int value, int min, int max)
    {
        Action act = () => Guard.AgainstOutOfRange(value, min, max, "param");
        act.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("param");
    }

    [Theory]
    [InlineData(1, 1, 10)]
    [InlineData(5, 1, 10)]
    [InlineData(10, 1, 10)]
    public void AgainstOutOfRange_ShouldPass_WhenInRange(int value, int min, int max)
    {
        Action act = () => Guard.AgainstOutOfRange(value, min, max, "param");
        act.Should().NotThrow();
    }

    [Fact]
    public void AgainstTooLong_ShouldThrow_WhenExceedsMaxLength()
    {
        var value = new string('a', 11);
        Action act = () => Guard.AgainstTooLong(value, 10, "param");
        act.Should().Throw<ArgumentException>().WithParameterName("param");
    }

    [Fact]
    public void AgainstTooLong_ShouldPass_WhenWithinMaxLength()
    {
        var value = new string('a', 10);
        Action act = () => Guard.AgainstTooLong(value, 10, "param");
        act.Should().NotThrow();
    }

    [Fact]
    public void AgainstTooLong_ShouldPass_WhenValueNull()
    {
        Action act = () => Guard.AgainstTooLong(null, 10, "param");
        act.Should().NotThrow();
    }
}
