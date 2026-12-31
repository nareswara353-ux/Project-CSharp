using Domain.Entities;
using Domain.Enums;
using Domain.Repositories;
using Domain.ValueObjects;
using FluentAssertions;
using Infrastructure.Data;
using Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Core.Tests.Infrastructure.Data.Repositories;

public class EfOrderRepositoryTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly IOrderRepository _repository;

    public EfOrderRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _repository = new EfOrderRepository(_context);
    }

    private async Task<Order> CreateOrderAsync(
        Guid customerId,
        OrderStatus status = OrderStatus.Draft,
        int lineCount = 1)
    {
        var order = new Order(customerId);

        for (var i = 0; i < lineCount; i++)
        {
            order.AddLine(
                Guid.NewGuid(),
                $"Product {i + 1}",
                new Money(10m * (i + 1), "USD"),
                new Quantity(i + 1));
        }

        if (status == OrderStatus.Confirmed) order.Confirm();
        if (status == OrderStatus.Shipped) { order.Confirm(); order.Ship(); }
        if (status == OrderStatus.Cancelled) order.Cancel();

        await _repository.AddAsync(order);
        await _repository.SaveChangesAsync();
        return order;
    }

    [Fact]
    public async Task GetByCustomerIdAsync_ShouldReturnOnlyOrdersForThatCustomer()
    {
        var customerA = Guid.NewGuid();
        var customerB = Guid.NewGuid();

        await CreateOrderAsync(customerA);
        await CreateOrderAsync(customerA);
        await CreateOrderAsync(customerB);

        var orders = await _repository.GetByCustomerIdAsync(customerA);

        orders.Should().HaveCount(2);
        orders.Should().OnlyContain(o => o.CustomerId == customerA);
    }

    [Fact]
    public async Task GetByCustomerIdAsync_ShouldReturnEmpty_WhenCustomerHasNoOrders()
    {
        var orders = await _repository.GetByCustomerIdAsync(Guid.NewGuid());

        orders.Should().BeEmpty();
    }

    [Fact]
    public async Task GetByCustomerIdAsync_ShouldIncludeLines()
    {
        var customerId = Guid.NewGuid();
        await CreateOrderAsync(customerId, lineCount: 3);

        var orders = await _repository.GetByCustomerIdAsync(customerId);

        orders.Should().HaveCount(1);
        orders.First().Lines.Should().HaveCount(3);
    }

    [Fact]
    public async Task GetByStatusAsync_ShouldReturnOnlyOrdersWithMatchingStatus()
    {
        var customerId = Guid.NewGuid();

        await CreateOrderAsync(customerId, OrderStatus.Draft);
        await CreateOrderAsync(customerId, OrderStatus.Confirmed);
        await CreateOrderAsync(customerId, OrderStatus.Confirmed);
        await CreateOrderAsync(customerId, OrderStatus.Shipped);

        var confirmed = await _repository.GetByStatusAsync(OrderStatus.Confirmed);

        confirmed.Should().HaveCount(2);
        confirmed.Should().OnlyContain(o => o.Status == OrderStatus.Confirmed);
    }

    [Fact]
    public async Task GetByStatusAsync_ShouldReturnEmpty_WhenNoMatchingStatus()
    {
        await CreateOrderAsync(Guid.NewGuid(), OrderStatus.Draft);

        var shipped = await _repository.GetByStatusAsync(OrderStatus.Shipped);

        shipped.Should().BeEmpty();
    }

    [Fact]
    public async Task GetWithLinesAsync_ShouldReturnOrderWithLines_WhenExists()
    {
        var customerId = Guid.NewGuid();
        var order = await CreateOrderAsync(customerId, lineCount: 2);

        var found = await _repository.GetWithLinesAsync(order.Id);

        found.Should().NotBeNull();
        found!.Id.Should().Be(order.Id);
        found.Lines.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetWithLinesAsync_ShouldReturnNull_WhenNotFound()
    {
        var found = await _repository.GetWithLinesAsync(Guid.NewGuid());

        found.Should().BeNull();
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
