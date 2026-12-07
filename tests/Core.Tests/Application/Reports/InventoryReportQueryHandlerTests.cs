using System.Linq.Expressions;
using Application.Reports;
using Domain.Entities;
using Domain.Repositories;
using Domain.ValueObjects;
using FluentAssertions;
using Moq;

namespace Core.Tests.Application.Reports;

public class InventoryReportQueryHandlerTests
{
    private readonly Mock<IRepository<Product>> _repo = new();
    private readonly InventoryReportQueryHandler _handler;

    public InventoryReportQueryHandlerTests()
    {
        _handler = new InventoryReportQueryHandler(_repo.Object);
    }

    private static Product CreateProduct(int stock, decimal price = 10m, bool active = true)
    {
        var p = new Product(
            "Item",
            "Desc",
            ProductSku.Create($"PRD-{Guid.NewGuid():N}".Substring(0, 10)),
            new Money(price, "USD"),
            stock);
        if (!active) p.Deactivate();
        return p;
    }

    [Fact]
    public async Task Handle_ShouldAggregateInventoryDataCorrectly()
    {
        var products = new List<Product>
        {
            CreateProduct(100, 10m), // Total value: 1000
            CreateProduct(5, 10m),   // Low stock (threshold 10), value: 50
            CreateProduct(0, 10m),   // Out of stock, value: 0
            CreateProduct(50, 10m, active: false) // Inactive, should be excluded from stats
        };

        _repo.Setup(r => r.GetAllAsync(
                It.IsAny<Expression<Func<Product, bool>>>(),
                It.IsAny<Func<IQueryable<Product>, IOrderedQueryable<Product>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        var result = await _handler.Handle(new InventoryReportQuery { LowStockThreshold = 10 }, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        var dto = result.Value;
        
        dto.TotalProducts.Should().Be(4);
        dto.ActiveProducts.Should().Be(3);
        dto.OutOfStockCount.Should().Be(1);
        dto.LowStockCount.Should().Be(1);
        dto.TotalInventoryValue.Should().Be(1050m); // 1000 + 50 + 0
        
        dto.LowStockProducts.Should().HaveCount(2); // Includes out of stock
        dto.LowStockProducts.Should().Contain(p => p.CurrentStock == 5);
        dto.LowStockProducts.Should().Contain(p => p.CurrentStock == 0);
    }

    [Fact]
    public async Task Handle_ShouldReturnEmptyReport_WhenNoProducts()
    {
        _repo.Setup(r => r.GetAllAsync(
                It.IsAny<Expression<Func<Product, bool>>>(),
                It.IsAny<Func<IQueryable<Product>, IOrderedQueryable<Product>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Product>());

        var result = await _handler.Handle(new InventoryReportQuery(), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalProducts.Should().Be(0);
        result.Value.TotalInventoryValue.Should().Be(0);
        result.Value.LowStockProducts.Should().BeEmpty();
    }
}
