using System.Linq.Expressions;
using Application.Reports;
using Domain.Entities;
using Domain.Enums;
using Domain.Repositories;
using Domain.ValueObjects;
using FluentAssertions;
using Moq;

namespace Core.Tests.Application.Reports;

public class SalesReportQueryHandlerTests
{
    private readonly Mock<IOrderRepository> _repo = new();
    private readonly SalesReportQueryHandler _handler;

    public SalesReportQueryHandlerTests()
    {
        _handler = new SalesReportQueryHandler(_repo.Object);
    }

    private static Order CreateOrder(OrderStatus status, decimal amount = 100m)
    {
        var order = new Order(Guid.NewGuid());
        order.AddLine(Guid.NewGuid(), "Item", new Money(amount, "USD"), new Quantity(1));
        if (status == OrderStatus.Confirmed) order.Confirm();
        if (status == OrderStatus.Shipped) { order.Confirm(); order.Ship(); }
        if (status == OrderStatus.Cancelled) order.Cancel();
        return order;
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenDateRangeInvalid()
    {
        var query = new SalesReportQuery
        {
            From = DateTime.UtcNow,
            To = DateTime.UtcNow.AddDays(-1)
        };

        var result = await _handler.Handle(query, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("INVALID_RANGE");
    }

    [Fact]
    public async Task Handle_ShouldCalculateRevenue_OnlyFromConfirmedAndShippedOrders()
    {
        var orders = new List<Order>
        {
            CreateOrder(OrderStatus.Confirmed, 100m),
            CreateOrder(OrderStatus.Shipped, 200m),
            CreateOrder(OrderStatus.Draft, 50m),     // Should not count
            CreateOrder(OrderStatus.Cancelled, 150m) // Should not count
        };

        _repo.Setup(r => r.GetAllAsync(
                It.IsAny<Expression<Func<Order, bool>>>(),
                It.IsAny<Func<IQueryable<Order>, IOrderedQueryable<Order>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(orders);

        var result = await _handler.Handle(new SalesReportQuery
        {
            From = DateTime.UtcNow.AddDays(-7),
            To = DateTime.UtcNow
        }, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        var dto = result.Value;
        dto.TotalOrders.Should().Be(4);
        dto.ConfirmedOrders.Should().Be(1); // status Confirmed (1) + Shipped (1) actually, wait
        // Let's re-evaluate: the handler logic counts Confirmed + Shipped as "confirmed"?
        // Looking at the handler: `confirmed = allOrders.Count(o => o.Status == OrderStatus.Confirmed || o.Status == OrderStatus.Shipped);`
        // So confirmed count = 2
        dto.ConfirmedOrders.Should().Be(2); 
        dto.ShippedOrders.Should().Be(1);
        dto.CancelledOrders.Should().Be(1);
        dto.TotalRevenue.Should().Be(300m); // 100 + 200
        dto.Currency.Should().Be("USD");
    }

    [Fact]
    public async Task Handle_ShouldReturnEmptyReport_WhenNoOrders()
    {
        _repo.Setup(r => r.GetAllAsync(
                It.IsAny<Expression<Func<Order, bool>>>(),
                It.IsAny<Func<IQueryable<Order>, IOrderedQueryable<Order>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Order>());

        var result = await _handler.Handle(new SalesReportQuery
        {
            From = DateTime.UtcNow.AddDays(-7),
            To = DateTime.UtcNow
        }, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalOrders.Should().Be(0);
        result.Value.TotalRevenue.Should().Be(0);
        result.Value.DailyBreakdown.Should().BeEmpty();
    }
}
