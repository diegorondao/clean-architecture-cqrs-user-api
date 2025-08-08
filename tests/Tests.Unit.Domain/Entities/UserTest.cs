using Domain.Entities;
using Domain.ValueObjects;
using Xunit;

namespace Tests.Unit.Domain.Entities;

public class UserTest
{
    [Theory]
    [InlineData("John Doe", "Software Developer")]
    [InlineData("Jane Smith", "Product Manager")]
    [InlineData("Bob Johnson", "Designer")]
    public void ShouldCreateAnInstanceOfTheUserClass(
        string name,
        string description)
    {
        var createdAt = DateTimeOffset.UtcNow;
        var createdAtFromTimestamp = (int)createdAt.ToUnixTimeSeconds();
        var id = Uuid.Factory("b62676be-a6f0-4bba-9ad2-e117826b6b36", "user#0b7b1506-74b7-4a6d-bdbd-1ad250f8c8d6");

        User user = new(id, createdAtFromTimestamp, name, description);

        Assert.Equal(id, user.Id);
        Assert.Equal(id.ToString(), user.Id.ToString());
        Assert.Equal(createdAtFromTimestamp, user.CreatedAt);
        Assert.Equal(name, user.Name);
        Assert.Equal(description, user.Description);
        Assert.Equal(createdAt.ToString("s"), user.GetCreatedFromString());
    }

    [Fact]
    public void ShouldCreateAnInstanceOfTheUserClassWithValidUuid()
    {
        var id = Uuid.Factory("b62676be-a6f0-4bba-9ad2-e117826b6b36", "user#0b7b1506-74b7-4a6d-bdbd-1ad250f8c8d6");
        var createdAt = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var name = "Test User";
        var description = "Test Description";

        var user = new User(id, createdAt, name, description);

        Assert.Equal(id, user.Id);
        Assert.Equal(name, user.Name);
        Assert.Equal(description, user.Description);
        Assert.Equal(createdAt, user.CreatedAt);
    }
}
