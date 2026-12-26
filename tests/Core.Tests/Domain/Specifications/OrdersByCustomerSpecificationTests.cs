using Domain.Entities;
using Domain.Specifications;
using FluentAssertions;

namespace Core.Tests.Domain.Specifications;

public class OrdersByCustomerSpecificationTests
{
    [Fact]
    public void Specification_ShouldHaveCriteria()
    {
        var spec = new OrdersByCustomerSpecification(Guid.NewGuid());
        spec.Criteria.Should().NotBeNull();
    }

    [Fact]
    public void Specification_ShouldMatchOrder_WithSameCustomerId()
    {
        var customerId = Guid.NewGuid();
        var spec = new OrdersByCustomerSpecification(customerId);
        var order = new Order(customerId);

        var compiled = spec.Criteria!.Compile();

        compiled(order).Should().BeTrue();
    }

    [Fact]
    public void Specification_ShouldNotMatchOrder_WithDifferentCustomerId()
    {
        var spec = new OrdersByCustomerSpecification(Guid.NewGuid());
        var order = new Order(Guid.NewGuid());

        var compiled = spec.Criteria!.Compile();

        compiled(order).Should().BeFalse();
    }

    [Fact]
    public void Specification_ShouldIncludeLines()
    {
        var spec = new OrdersByCustomerSpecification(Guid.NewGuid());
        spec.Includes.Should().HaveCount(1);
    }

    [Fact]
    public void Specification_ShouldOrderByDescendingOrderDate()
    {
        var spec = new OrdersByCustomerSpecification(Guid.NewGuid());
        spec.OrderByDescending.Should().NotBeNull();
    }
}
