using Domain.Entities;
using Domain.ValueObjects;
using FluentAssertions;

namespace Core.Tests.Domain.Entities;

public class OrderLineTests
{
    private static OrderLine CreateLine(
        decimal price = 10m,
        int quantity = 2,
        string currency = "USD")
    {
        return new OrderLine(
            Guid.NewGuid(),
            "Test Product",
            new Money(price, currency),
            new Quantity(quantity));
    }

    [Fact]
    public void Constructor_ShouldCreateLine_WhenValid()
    {
        var productId = Guid.NewGuid();
        var line = new OrderLine(productId, "Widget", new Money(10m, "USD"), new Quantity(2));

        line.ProductId.Should().Be(productId);
        line.ProductName.Should().Be("Widget");
        line.UnitPrice.Amount.Should().Be(10m);
        line.Quantity.Value.Should().Be(2);
    }

    [Fact]
    public void GetSubtotal_ShouldMultiplyPriceAndQuantity()
    {
        var line = CreateLine(price: 15.50m, quantity: 3);
        var subtotal = line.GetSubtotal();
        subtotal.Amount.Should().Be(46.50m);
        subtotal.Currency.Should().Be("USD");
    }

    [Fact]
    public void IncreaseQuantity_ShouldAddToExistingQuantity()
    {
        var line = CreateLine(quantity: 2);
        line.IncreaseQuantity(new Quantity(3));
        line.Quantity.Value.Should().Be(5);
    }
}
