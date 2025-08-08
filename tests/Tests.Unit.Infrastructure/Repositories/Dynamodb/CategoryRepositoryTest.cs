using Amazon.DynamoDBv2.DataModel;
using Domain.Entities;
using Domain.ValueObjects;
using Infrastructure.Repositories.Dynamodb;
using Moq;
using Xunit;

namespace Tests.Unit.Infrastructure.Repositories.Dynamodb;

public class CategoryRepositoryTest
{
    [Fact]
    public async void ShouldFindByUuidCategory()
    {
        var myCompany = "b62676be-a6f0-4bba-9ad2-e117826b6b36";
        var myId = "0b7b1506-74b7-4a6d-bdbd-1ad250f8c8d6";
        var uuid = Uuid.Factory(myCompany, "user", myId);

        var categoryMapper = new CategoryMapper
        {
            Pk = uuid.ToString(),
            Sk = "company#12313.category",
            Description = "Test Category",
            CreatedAt = 1234567890
        };

        var dynamodb = new Mock<IDynamoDBContext>();
        dynamodb.Setup(x => x.LoadAsync<CategoryMapper>(It.IsAny<string>(), It.IsAny<string>(), default))
            .Returns(Task.FromResult(categoryMapper));

        var repository = new CategoryRepository(dynamodb.Object);

        var expected = await repository.FindByUuid(uuid);

        Assert.Equal(expected.Id, uuid);
        Assert.Equal(expected.Description, categoryMapper.Description);
    }

    [Fact]
    public async void ShouldInsertAnewCategoryRecord()
    {
        var category = new Category(
            Uuid.Factory("b62676be-a6f0-4bba-9ad2-e117826b6b36", "user#0b7b1506-74b7-4a6d-bdbd-1ad250f8c8d6"),
            1234567890,
            "Test Category"
        );

        var dynamodb = new Mock<IDynamoDBContext>();
        dynamodb.Setup(c => c.SaveAsync(It.IsAny<CategoryMapper>(), It.IsAny<CancellationToken>()));

        var repository = new CategoryRepository(dynamodb.Object);

        var expected = await repository.Save(category);

        Assert.Equal(expected.Id, category.Id);
        Assert.Equal(expected.Id.ToString(), category.Id.ToString());
        Assert.Equal(expected.Description, category.Description);
        Assert.Equal(expected.CreatedAt, category.CreatedAt);
        Assert.Equal(expected.GetCreatedFromString(), category.GetCreatedFromString());
    }

    [Fact]
    public async void ShouldDeleteAnInstanceOfTheCategoryClass()
    {
        var uuid = Uuid.Factory("b62676be-a6f0-4bba-9ad2-e117826b6b36", "user#0b7b1506-74b7-4a6d-bdbd-1ad250f8c8d6");

        var dynamodb = new Mock<IDynamoDBContext>();
        dynamodb.Setup(c => c.DeleteAsync("category#1", It.IsAny<CancellationToken>()));
        var repository = new CategoryRepository(dynamodb.Object);

        var result = await repository.Delete(uuid);

        Assert.True(result);
    }
}
