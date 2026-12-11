using Domain.ValueObjects;
using FluentAssertions;

namespace Core.Tests.Domain.ValueObjects;

public class DiscountTests
{
    [Fact]
    public void Percentage_ShouldCreate_WhenValid()
    {
        var d = Discount.Percentage(10m, "PROMO");
        d.Type.Should().Be(DiscountType.Percentage);
        d.Value.Should().Be(10m);
        d.Code.Should().Be("PROMO");
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void Percentage_ShouldThrow_WhenInvalid(decimal percent)
    {
        Action act = () => Discount.Percentage(percent);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void FixedAmount_ShouldCreate_WhenValid()
    {
        var d = Discount.FixedAmount(15m, "USD", "SAVE15");
        d.Type.Should().Be(DiscountType.FixedAmount);
        d.Value.Should().Be(15m);
        d.Currency.Should().Be("USD");
    }

    [Fact]
    public void ApplyTo_ShouldReduceByPercentage()
    {
        var discount = Discount.Percentage(10m);
        var original = new Money(100m, "USD");
        var result = discount.ApplyTo(original);
        result.Amount.Should().Be(90m);
    }

    [Fact]
    public void ApplyTo_ShouldReduceByFixedAmount()
    {
        var discount = Discount.FixedAmount(20m, "USD");
        var original = new Money(100m, "USD");
        var result = discount.ApplyTo(original);
        result.Amount.Should().Be(80m);
    }

    [Fact]
    public void ApplyTo_ShouldThrow_WhenCurrencyMismatch()
    {
        var discount = Discount.FixedAmount(20m, "EUR");
        var original = new Money(100m, "USD");
        Action act = () => discount.ApplyTo(original);
        act.Should().Throw<InvalidOperationException>().WithMessage("*Cannot apply EUR discount to USD amount*");
    }

    [Fact]
    public void ApplyTo_ShouldClampToZero_WhenFixedAmountExceedsTotal()
    {
        var discount = Discount.FixedAmount(200m, "USD");
        var original = new Money(100m, "USD");
        var result = discount.ApplyTo(original);
        result.Amount.Should().Be(0m);
    }
}
