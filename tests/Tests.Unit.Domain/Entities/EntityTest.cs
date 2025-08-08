using Domain.Entities;
using Domain.ValueObjects;
using Xunit;

namespace Tests.Unit.Domain.Entities;

public class EntityTest
{
    [Fact]
    public void ShouldCreateAnInstanceOfTheEntityClass()
    {
        var id = Uuid.Factory("b62676be-a6f0-4bba-9ad2-e117826b6b36", "user#0b7b1506-74b7-4a6d-bdbd-1ad250f8c8d6");
        var createdAt = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        var entity = new Entity(id, createdAt);

        Assert.Equal(id, entity.Id);
        Assert.Equal(createdAt, entity.CreatedAt);
    }
}
