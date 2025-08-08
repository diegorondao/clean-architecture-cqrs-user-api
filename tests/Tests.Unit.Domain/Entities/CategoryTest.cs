using Domain.Entities;
using Domain.ValueObjects;
using Xunit;

namespace Tests.Unit.Domain.Entities;

public class CategoryTest
{
    [Theory]
    [InlineData("Category 1")]
    [InlineData("Category 2")]
    [InlineData("Category 3")]
    public void ShouldCreateAnInstanceOfTheCategoryClass(string description)
    {
        var createdAt = DateTimeOffset.UtcNow;
        var createdAtFromTimestamp = (int)createdAt.ToUnixTimeSeconds();
        var id = Uuid.Factory("b62676be-a6f0-4bba-9ad2-e117826b6b36", "user#0b7b1506-74b7-4a6d-bdbd-1ad250f8c8d6");

        Category category = new(id, createdAtFromTimestamp, description);

        Assert.Equal(id, category.Id);
        Assert.Equal(id.ToString(), category.Id.ToString());
        Assert.Equal(createdAtFromTimestamp, category.CreatedAt);
        Assert.Equal(description, category.Description);
        Assert.Equal(createdAt.ToString("s"), category.GetCreatedFromString());
    }

    [Fact]
    public void ShouldCreateAnInstanceOfTheCategoryClassWithValidUuid()
    {
        var id = Uuid.Factory("b62676be-a6f0-4bba-9ad2-e117826b6b36", "user#0b7b1506-74b7-4a6d-bdbd-1ad250f8c8d6");
        var createdAt = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var description = "Test Category";

        var category = new Category(id, createdAt, description);

        Assert.Equal(id, category.Id);
        Assert.Equal(description, category.Description);
        Assert.Equal(createdAt, category.CreatedAt);
    }
}
