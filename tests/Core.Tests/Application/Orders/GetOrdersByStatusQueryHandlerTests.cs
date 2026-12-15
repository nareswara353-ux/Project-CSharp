using Application.Orders;
using Domain.Entities;
using Domain.Enums;
using Domain.Repositories;
using Domain.ValueObjects;
using FluentAssertions;
using Moq;

namespace Core.Tests.Application.Orders;

public class GetOrdersByStatusQueryHandlerTests
{
    private readonly Mock<IOrderRepository> _repo = new();
    private readonly GetOrdersByStatusQueryHandler _handler;

    public GetOrdersByStatusQueryHandlerTests()
    {
        _handler = new GetOrdersByStatusQueryHandler(_repo.Object);
    }

    private static Order CreateOrderWithLine(OrderStatus status)
    {
        var order = new Order(Guid.NewGuid());
        order.AddLine(Guid.NewGuid(), "Widget", new Money(50m, "USD"), new Quantity(2));

        if (status == OrderStatus.Confirmed) order.Confirm();
        if (status == OrderStatus.Shipped) { order.Confirm(); order.Ship(); }
        if (status == OrderStatus.Cancelled) order.Cancel();

        return order;
    }

    [Fact]
    public async Task Handle_ShouldReturnOrders_WhenStatusMatches()
    {
        var orders = new List<Order>
        {
            CreateOrderWithLine(OrderStatus.Confirmed),
            CreateOrderWithLine(OrderStatus.Confirmed)
        };

        _repo.Setup(r => r.GetByStatusAsync(OrderStatus.Confirmed, It.IsAny<CancellationToken>()))
            .ReturnsAsync(orders);

        var result = await _handler.Handle(
            new GetOrdersByStatusQuery { Status = OrderStatus.Confirmed },
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(2);
        result.Value[0].Status.Should().Be("Confirmed");
        result.Value[0].TotalAmount.Should().Be(100m);
        result.Value[0].Currency.Should().Be("USD");
    }

    [Fact]
    public async Task Handle_ShouldReturnEmptyList_WhenNoOrdersMatchStatus()
    {
        _repo.Setup(r => r.GetByStatusAsync(OrderStatus.Shipped, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Order>());

        var result = await _handler.Handle(
            new GetOrdersByStatusQuery { Status = OrderStatus.Shipped },
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenRepositoryThrows()
    {
        _repo.Setup(r => r.GetByStatusAsync(It.IsAny<OrderStatus>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("DB failure"));

        var result = await _handler.Handle(
            new GetOrdersByStatusQuery { Status = OrderStatus.Draft },
            CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("GET_ORDERS_FAILED");
    }
}
