using Application.Products;
using Domain.Entities;
using Domain.Repositories;
using Domain.ValueObjects;
using FluentAssertions;
using Moq;

namespace Core.Tests.Application.Products;

public class ActivateProductCommandHandlerTests
{
    private readonly Mock<IRepository<Product>> _repo = new();
    private readonly ActivateProductCommandHandler _handler;

    public ActivateProductCommandHandlerTests()
    {
        _handler = new ActivateProductCommandHandler(_repo.Object);
    }

    private static Product CreateInactiveProduct()
    {
        var p = new Product(
            "Widget",
            "Description",
            ProductSku.Create("PRD-001"),
            new Money(10m, "USD"),
            100);

        p.Deactivate();
        return p;
    }

    [Fact]
    public async Task Handle_ShouldActivateProduct_WhenProductExists()
    {
        var product = CreateInactiveProduct();
        var command = new ActivateProductCommand { Id = product.Id };

        _repo.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        product.IsActive.Should().BeTrue();
        _repo.Verify(r => r.Update(product), Times.Once);
        _repo.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenProductNotFound()
    {
        var command = new ActivateProductCommand { Id = Guid.NewGuid() };

        _repo.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
        _repo.Verify(r => r.Update(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenRepositoryThrows()
    {
        var product = CreateInactiveProduct();
        var command = new ActivateProductCommand { Id = product.Id };

        _repo.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);
        _repo.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("DB failure"));

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("ACTIVATE_FAILED");
    }
}
