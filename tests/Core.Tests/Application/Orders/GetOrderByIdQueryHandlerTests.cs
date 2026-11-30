using Application.Orders;
using Domain.Entities;
using Domain.Enums;
using Domain.Repositories;
using Domain.ValueObjects;
using FluentAssertions;
using Moq;

namespace Core.Tests.Application.Orders;

public class GetOrderByIdQueryHandlerTests
{
    private readonly Mock<IOrderRepository> _repo = new();
    private readonly GetOrderByIdQueryHandler _handler;

    public GetOrderByIdQueryHandlerTests()
    {
        _handler = new GetOrderByIdQueryHandler(_repo.Object);
    }

    private static Order CreateOrderWithLines()
    {
        var order = new Order(Guid.NewGuid());
        order.AddLine(Guid.NewGuid(), "Widget", new Money(10m, "USD"), new Quantity(2));
        order.AddLine(Guid.NewGuid(), "Gadget", new Money(20m, "USD"), new Quantity(1));
        return order;
    }

    [Fact]
    public async Task Handle_ShouldReturnOrderDto_WithCorrectTotals()
    {
        var order = CreateOrderWithLines();
        var query = new GetOrderByIdQuery { Id = order.Id };

        _repo.Setup(r => r.GetWithLinesAsync(order.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        var result = await _handler.Handle(query, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        var dto = result.Value;
        dto.Id.Should().Be(order.Id);
        dto.CustomerId.Should().Be(order.CustomerId);
        dto.Status.Should().Be("Draft");
        dto.Lines.Should().HaveCount(2);
        dto.TotalAmount.Should().Be(40m);
        dto.Currency.Should().Be("USD");
        dto.TotalItemCount.Should().Be(3);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenOrderNotFound()
    {
        var query = new GetOrderByIdQuery { Id = Guid.NewGuid() };

        _repo.Setup(r => r.GetWithLinesAsync(query.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Order?)null);

        var result = await _handler.Handle(query, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
    }
}
