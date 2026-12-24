using Domain.Common;
using FluentAssertions;

namespace Core.Tests.Domain.Common;

public class EntityEqualityTests
{
    private sealed class TestEntity : Entity
    {
        public string Name { get; }
        public TestEntity() : base() { Name = "default"; }
        public TestEntity(Guid id, string name = "named") : base(id) { Name = name; }
    }

    private sealed class OtherEntity : Entity
    {
        public OtherEntity(Guid id) : base(id) { }
    }

    [Fact]
    public void Equals_ShouldReturnTrue_ForSameInstance()
    {
        var entity = new TestEntity();
        var sameRef = entity;

        entity.Equals(sameRef).Should().BeTrue();
        (entity == sameRef).Should().BeTrue();
    }

    [Fact]
    public void Equals_ShouldReturnTrue_ForSameIdDifferentInstance()
    {
        var id = Guid.NewGuid();
        var entity1 = new TestEntity(id, "one");
        var entity2 = new TestEntity(id, "two");

        entity1.Equals(entity2).Should().BeTrue();
        (entity1 == entity2).Should().BeTrue();
        (entity1 != entity2).Should().BeFalse();
    }

    [Fact]
    public void Equals_ShouldReturnFalse_ForDifferentId()
    {
        var entity1 = new TestEntity();
        var entity2 = new TestEntity();

        entity1.Equals(entity2).Should().BeFalse();
        (entity1 == entity2).Should().BeFalse();
        (entity1 != entity2).Should().BeTrue();
    }

    [Fact]
    public void Equals_ShouldReturnFalse_ForDifferentEntityTypes_EvenWithSameId()
    {
        var id = Guid.NewGuid();
        var entity1 = new TestEntity(id);
        var entity2 = new OtherEntity(id);

        entity1.Equals(entity2).Should().BeFalse();
        (entity1 == entity2).Should().BeFalse();
    }

    [Fact]
    public void Equals_ShouldReturnFalse_WhenComparedToNull()
    {
        var entity = new TestEntity();

        entity.Equals(null).Should().BeFalse();
        (entity == null).Should().BeFalse();
        (null == entity).Should().BeFalse();
    }

    [Fact]
    public void Equals_ShouldReturnFalse_WhenComparedToNonEntityObject()
    {
        var entity = new TestEntity();

        entity.Equals("not-an-entity").Should().BeFalse();
        entity.Equals(42).Should().BeFalse();
    }

    [Fact]
    public void Operators_ShouldHandleBothNull()
    {
        TestEntity? left = null;
        TestEntity? right = null;

        (left == right).Should().BeTrue();
        (left != right).Should().BeFalse();
    }

    [Fact]
    public void Operators_ShouldHandleOneNull()
    {
        var entity = new TestEntity();
        TestEntity? nullEntity = null;

        (entity == nullEntity).Should().BeFalse();
        (nullEntity == entity).Should().BeFalse();
        (entity != nullEntity).Should().BeTrue();
        (nullEntity != entity).Should().BeTrue();
    }

    [Fact]
    public void GetHashCode_ShouldBeEqual_ForSameId()
    {
        var id = Guid.NewGuid();
        var entity1 = new TestEntity(id);
        var entity2 = new TestEntity(id);

        entity1.GetHashCode().Should().Be(entity2.GetHashCode());
    }

    [Fact]
    public void GetHashCode_ShouldBeDifferent_ForDifferentId()
    {
        var entity1 = new TestEntity();
        var entity2 = new TestEntity();

        entity1.GetHashCode().Should().NotBe(entity2.GetHashCode());
    }

    [Fact]
    public void DefaultConstructor_ShouldGenerateNewId()
    {
        var entity1 = new TestEntity();
        var entity2 = new TestEntity();

        entity1.Id.Should().NotBe(Guid.Empty);
        entity1.Id.Should().NotBe(entity2.Id);
    }

    [Fact]
    public void IdConstructor_ShouldUseProvidedId()
    {
        var id = Guid.NewGuid();
        var entity = new TestEntity(id);

        entity.Id.Should().Be(id);
    }
}
