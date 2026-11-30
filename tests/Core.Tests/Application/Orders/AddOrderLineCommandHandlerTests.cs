using Application.Orders;
using Domain.Entities;
using Domain.Enums;
using Domain.Repositories;
using Domain.ValueObjects;
using FluentAssertions;
using Moq;

namespace Core.Tests.Application.Orders;

public class AddOrderLineCommandHandlerTests
{
    private readonly Mock<IOrderRepository> _repo = new();
    private readonly AddOrderLineCommandHandler _handler;

    public AddOrderLineCommandHandlerTests()
    {
        _handler = new AddOrderLineCommandHandler(_repo.Object);
    }

    private static Order CreateDraftOrder() => new(Guid.NewGuid());

    private static AddOrderLineCommand CreateCommand(Guid orderId) => new()
    {
        OrderId = orderId,
        ProductId = Guid.NewGuid(),
        ProductName = "New Widget",
        UnitPrice = 15m,
        Currency = "USD",
        Quantity = 3
    };

    [Fact]
    public async Task Handle_ShouldAddLine_WhenOrderIsDraft()
    {
        var order = CreateDraftOrder();
        var command = CreateCommand(order.Id);

        _repo.Setup(r => r.GetWithLinesAsync(order.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        order.Lines.Should().HaveCount(1);
        order.Lines.First().Quantity.Value.Should().Be(3);
        _repo.Verify(r => r.Update(order), Times.Once);
        _repo.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenOrderNotFound()
    {
        var command = CreateCommand(Guid.NewGuid());

        _repo.Setup(r => r.GetWithLinesAsync(command.OrderId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Order?)null);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
        _repo.Verify(r => r.Update(It.IsAny<Order>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenOrderIsNotDraft()
    {
        var order = CreateDraftOrder();
        order.AddLine(Guid.NewGuid(), "Existing", new Money(5m, "USD"), new Quantity(1));
        order.Confirm();

        var command = CreateCommand(order.Id);
        _repo.Setup(r => r.GetWithLinesAsync(order.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("BUSINESS_RULE_VIOLATION");
        result.Error.Should().Contain("Only Draft orders can be modified");
        _repo.Verify(r => r.Update(It.IsAny<Order>()), Times.Never);
    }
}
