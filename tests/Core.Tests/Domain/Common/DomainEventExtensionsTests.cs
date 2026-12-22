using Domain.Common;
using Domain.Entities;
using Domain.Events;
using Domain.ValueObjects;
using FluentAssertions;

namespace Core.Tests.Domain.Common;

public class DomainEventExtensionsTests
{
    private static Customer CreateCustomer()
    {
        return new Customer(
            "John",
            "Doe",
            Email.Create("john@example.com"),
            new Address("123 Main St", "New York", "NY", "10001", "USA"));
    }

    [Fact]
    public void HasDomainEvents_ShouldReturnFalse_WhenNoEvents()
    {
        var customer = CreateCustomer();

        customer.HasDomainEvents().Should().BeFalse();
    }

    [Fact]
    public void HasDomainEvents_ShouldReturnTrue_WhenEventsExist()
    {
        var customer = CreateCustomer();
        // Customer doesn't have public way to add events currently; using reflection-free approach:
        // Use a custom test entity instead
        var entity = new TestAggregate();
        entity.AddTestEvent(new TestEvent());

        entity.HasDomainEvents().Should().BeTrue();
    }

    [Fact]
    public void GetDomainEvents_ShouldReturnMatchingEvents()
    {
        var entity = new TestAggregate();
        var testEvent1 = new TestEvent();
        var testEvent2 = new TestEvent();
        entity.AddTestEvent(testEvent1);
        entity.AddTestEvent(testEvent2);

        var events = entity.GetDomainEvents<TestEvent>().ToList();

        events.Should().HaveCount(2);
        events.Should().Contain(testEvent1);
        events.Should().Contain(testEvent2);
    }

    [Fact]
    public void GetDomainEvents_ShouldReturnEmpty_WhenNoMatchingType()
    {
        var entity = new TestAggregate();
        entity.AddTestEvent(new TestEvent());

        var events = entity.GetDomainEvents<CustomerCreatedEvent>().ToList();

        events.Should().BeEmpty();
    }

    [Fact]
    public void HasDomainEvent_ShouldReturnTrue_WhenMatchingEventExists()
    {
        var entity = new TestAggregate();
        entity.AddTestEvent(new TestEvent());

        entity.HasDomainEvent<TestEvent>().Should().BeTrue();
    }

    [Fact]
    public void HasDomainEvent_ShouldReturnFalse_WhenNoMatchingEvent()
    {
        var entity = new TestAggregate();

        entity.HasDomainEvent<TestEvent>().Should().BeFalse();
    }

    private sealed class TestEvent : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }

    private sealed class TestAggregate : Entity
    {
        public void AddTestEvent(IDomainEvent domainEvent) => AddDomainEvent(domainEvent);
    }
}
