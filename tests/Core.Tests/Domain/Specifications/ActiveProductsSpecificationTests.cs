using Domain.Entities;
using Domain.Specifications;
using Domain.ValueObjects;
using FluentAssertions;

namespace Core.Tests.Domain.Specifications;

public class ActiveProductsSpecificationTests
{
    private static Product CreateProduct(bool active = true)
    {
        var product = new Product(
            "Widget",
            "Description",
            ProductSku.Create($"PRD-{Guid.NewGuid():N}".Substring(0, 10)),
            new Money(10m, "USD"),
            100);

        if (!active) product.Deactivate();
        return product;
    }

    [Fact]
    public void Specification_ShouldHaveCriteria()
    {
        var spec = new ActiveProductsSpecification();
        spec.Criteria.Should().NotBeNull();
    }

    [Fact]
    public void Specification_ShouldMatchActiveProduct()
    {
        var spec = new ActiveProductsSpecification();
        var product = CreateProduct(active: true);

        var compiled = spec.Criteria!.Compile();

        compiled(product).Should().BeTrue();
    }

    [Fact]
    public void Specification_ShouldNotMatchInactiveProduct()
    {
        var spec = new ActiveProductsSpecification();
        var product = CreateProduct(active: false);

        var compiled = spec.Criteria!.Compile();

        compiled(product).Should().BeFalse();
    }

    [Fact]
    public void Specification_ShouldHaveOrderBySet()
    {
        var spec = new ActiveProductsSpecification();
        spec.OrderBy.Should().NotBeNull();
    }
}
