using Domain.Entities;
using Domain.Specifications;
using Domain.ValueObjects;
using FluentAssertions;

namespace Core.Tests.Domain.Specifications;

public class ProductBySkuSpecificationTests
{
    private static Product CreateProduct(string sku) => new(
        "Widget",
        "Description",
        ProductSku.Create(sku),
        new Money(10m, "USD"),
        100);

    [Fact]
    public void Specification_ShouldHaveCriteria()
    {
        var spec = new ProductBySkuSpecification("PRD-001");
        spec.Criteria.Should().NotBeNull();
    }

    [Fact]
    public void Specification_ShouldMatchProduct_WithSameSku()
    {
        var spec = new ProductBySkuSpecification("PRD-001");
        var product = CreateProduct("PRD-001");

        var compiled = spec.Criteria!.Compile();

        compiled(product).Should().BeTrue();
    }

    [Fact]
    public void Specification_ShouldBeCaseInsensitive()
    {
        var spec = new ProductBySkuSpecification("prd-001");
        var product = CreateProduct("PRD-001");

        var compiled = spec.Criteria!.Compile();

        compiled(product).Should().BeTrue();
    }

    [Fact]
    public void Specification_ShouldNotMatchProduct_WithDifferentSku()
    {
        var spec = new ProductBySkuSpecification("PRD-001");
        var product = CreateProduct("PRD-002");

        var compiled = spec.Criteria!.Compile();

        compiled(product).Should().BeFalse();
    }

    [Fact]
    public void Specification_ShouldAcceptProductSkuValueObject()
    {
        var sku = ProductSku.Create("PRD-001");
        var spec = new ProductBySkuSpecification(sku);
        var product = CreateProduct("PRD-001");

        var compiled = spec.Criteria!.Compile();

        compiled(product).Should().BeTrue();
    }

    [Fact]
    public void Specification_ShouldTrimInputString()
    {
        var spec = new ProductBySkuSpecification("  PRD-001  ");
        var product = CreateProduct("PRD-001");

        var compiled = spec.Criteria!.Compile();

        compiled(product).Should().BeTrue();
    }
}
