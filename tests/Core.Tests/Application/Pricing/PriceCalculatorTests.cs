using Application.Pricing;
using Domain.ValueObjects;
using FluentAssertions;

namespace Core.Tests.Application.Pricing;

public class PriceCalculatorTests
{
    private readonly PriceCalculator _calculator = new();

    [Fact]
    public void CalculateTotal_ShouldReturnSubtotal_WhenNoDiscount()
    {
        var subtotal = new Money(100m, "USD");
        var result = _calculator.CalculateTotal(subtotal, null);
        result.Amount.Should().Be(100m);
    }

    [Fact]
    public void CalculateTotal_ShouldApplyPercentageDiscount()
    {
        var subtotal = new Money(100m, "USD");
        var discount = Discount.Percentage(10m);
        var result = _calculator.CalculateTotal(subtotal, discount);
        result.Amount.Should().Be(90m);
    }

    [Fact]
    public void CalculateTotal_ShouldApplyFixedAmountDiscount()
    {
        var subtotal = new Money(100m, "USD");
        var discount = Discount.FixedAmount(20m, "USD");
        var result = _calculator.CalculateTotal(subtotal, discount);
        result.Amount.Should().Be(80m);
    }

    [Fact]
    public void CalculateTotalWithTax_ShouldApplyDiscountThenTax()
    {
        var subtotal = new Money(100m, "USD");
        var discount = Discount.Percentage(10m); // 10% off = 90
        var tax = new Percentage(8.5m);          // 8.5% of 90 = 7.65
        var result = _calculator.CalculateTotalWithTax(subtotal, discount, tax);
        result.Amount.Should().Be(97.65m);
    }

    [Fact]
    public void CalculateTotal_ShouldThrow_WhenSubtotalNull()
    {
        Action act = () => _calculator.CalculateTotal(null!, null);
        act.Should().Throw<ArgumentNullException>();
    }
}
