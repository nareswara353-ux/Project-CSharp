using Domain.ValueObjects;
using FluentAssertions;

namespace Core.Tests.Domain.ValueObjects;

public class QuantityTests
{
    [Fact]
    public void Constructor_ShouldCreate_WhenNonNegative()
    {
        var q = new Quantity(10);
        q.Value.Should().Be(10);
    }

    [Fact]
    public void Constructor_ShouldAllowZero()
    {
        var q = new Quantity(0);
        q.IsZero.Should().BeTrue();
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Constructor_ShouldThrow_WhenNegative(int value)
    {
        Action act = () => new Quantity(value);
        act.Should().Throw<ArgumentException>().WithMessage("*Quantity cannot be negative*");
    }

    [Fact]
    public void Add_ShouldSumValues()
    {
        var result = new Quantity(5).Add(new Quantity(3));
        result.Value.Should().Be(8);
    }

    [Fact]
    public void Subtract_ShouldReduceValue()
    {
        var result = new Quantity(10).Subtract(new Quantity(4));
        result.Value.Should().Be(6);
    }

    [Fact]
    public void Subtract_ShouldThrow_WhenWouldBeNegative()
    {
        Action act = () => new Quantity(3).Subtract(new Quantity(10));
        act.Should().Throw<InvalidOperationException>().WithMessage("*negative*");
    }

    [Fact]
    public void Multiply_ShouldMultiplyValue()
    {
        var result = new Quantity(5).Multiply(3);
        result.Value.Should().Be(15);
    }

    [Fact]
    public void Multiply_ShouldThrow_WhenMultiplierNegative()
    {
        Action act = () => new Quantity(5).Multiply(-1);
        act.Should().Throw<ArgumentException>().WithMessage("*Multiplier cannot be negative*");
    }

    [Fact]
    public void IsPositive_ShouldReturnTrue_WhenGreaterThanZero()
    {
        var q = new Quantity(1);
        q.IsPositive.Should().BeTrue();
        q.IsZero.Should().BeFalse();
    }

    [Fact]
    public void Equality_ShouldReturnTrue_WhenSameValue()
    {
        var q1 = new Quantity(5);
        var q2 = new Quantity(5);
        q1.Equals(q2).Should().BeTrue();
    }

    [Fact]
    public void Equality_ShouldReturnFalse_WhenDifferentValue()
    {
        var q1 = new Quantity(5);
        var q2 = new Quantity(10);
        q1.Equals(q2).Should().BeFalse();
    }
}
