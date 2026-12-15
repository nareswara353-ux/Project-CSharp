using Application.Products;
using Domain.Entities;
using Domain.Repositories;
using Domain.ValueObjects;
using FluentAssertions;
using Moq;

namespace Core.Tests.Application.Products;

public class GetProductByIdQueryHandlerTests
{
    private readonly Mock<IRepository<Product>> _repo = new();
    private readonly GetProductByIdQueryHandler _handler;
    private readonly Product _product;

    public GetProductByIdQueryHandlerTests()
    {
        _handler = new GetProductByIdQueryHandler(_repo.Object);
        _product = new Product(
            "Widget",
            "A fine widget",
            ProductSku.Create("PRD-001"),
            new Money(99.99m, "USD"),
            42);
    }

    [Fact]
    public async Task Handle_ShouldReturnProductDto_WhenProductExists()
    {
        _repo.Setup(r => r.GetByIdAsync(_product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_product);

        var result = await _handler.Handle(
            new GetProductByIdQuery { Id = _product.Id },
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        var dto = result.Value;
        dto.Id.Should().Be(_product.Id);
        dto.Name.Should().Be("Widget");
        dto.Description.Should().Be("A fine widget");
        dto.Sku.Should().Be("PRD-001");
        dto.Price.Should().Be(99.99m);
        dto.Currency.Should().Be("USD");
        dto.StockQuantity.Should().Be(42);
        dto.IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenProductNotFound()
    {
        _repo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        var result = await _handler.Handle(
            new GetProductByIdQuery { Id = Guid.NewGuid() },
            CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
    }
}
