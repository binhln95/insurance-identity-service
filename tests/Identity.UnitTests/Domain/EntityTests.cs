using FluentAssertions;
using Identity.Domain.Common;

namespace Identity.UnitTests.Domain;

public class EntityTests
{
    private sealed class TestEntity(Guid id) : Entity<Guid>(id);

    [Fact]
    public void Entities_with_same_id_are_equal()
    {
        var id = Guid.NewGuid();

        new TestEntity(id).Should().Be(new TestEntity(id));
    }

    [Fact]
    public void Entities_with_different_ids_are_not_equal()
    {
        new TestEntity(Guid.NewGuid()).Should().NotBe(new TestEntity(Guid.NewGuid()));
    }
}
