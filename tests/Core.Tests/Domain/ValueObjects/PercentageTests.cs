using Domain.ValueObjects;
using FluentAssertions;

namespace Core.Tests.Domain.ValueObjects;

public class PercentageTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(50)]
    [InlineData(100)]
    [InlineData(8.5)]
    public void Constructor_ShouldCreate_WhenValueInRange(decimal value)
    {
        var p = new Percentage(value);
        p.Value.Should().Be(value);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(100.01)]
    public void Constructor_ShouldThrow_WhenOutOfRange(decimal value)
    {
        Action act = () => new Percentage(value);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void AsFraction_ShouldConvertCorrectly()
    {
        var p = new Percentage(50);
        p.AsFraction().Should().Be(0.5m);
    }

    [Fact]
    public void FromFraction_ShouldConvertCorrectly()
    {
        var p = Percentage.FromFraction(0.25m);
        p.Value.Should().Be(25m);
    }

    [Fact]
    public void ApplyTo_ShouldCalculatePortion()
    {
        var p = new Percentage(10);
        var amount = new Money(100m, "USD");
        var result = p.ApplyTo(amount);
        result.Amount.Should().Be(10m);
    }

    [Fact]
    public void Discount_ShouldSubtractPortion()
    {
        var p = new Percentage(20);
        var amount = new Money(100m, "USD");
        var result = p.Discount(amount);
        result.Amount.Should().Be(80m);
    }

    [Fact]
    public void AddTo_ShouldAddPortion()
    {
        var p = new Percentage(8.5m);
        var amount = new Money(100m, "USD");
        var result = p.AddTo(amount);
        result.Amount.Should().Be(108.5m);
    }
}
