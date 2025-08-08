using Amazon.DynamoDBv2.DataModel;
using Domain.Entities;
using Domain.ValueObjects;
using Infrastructure.Repositories.Dynamodb;
using Moq;
using Xunit;

namespace Tests.Unit.Infrastructure.Repositories.Dynamodb;

public class UserRepositoryTest
{
    [Fact]
    public async void ShouldFindByUuidUser()
    {
        var myCompany = "b62676be-a6f0-4bba-9ad2-e117826b6b36";
        var myId = "0b7b1506-74b7-4a6d-bdbd-1ad250f8c8d6";
        var uuid = Uuid.Factory(myCompany, "user", myId);

        var userMapper = new UserMapper
        {
            Pk = uuid.ToString(),
            Sk = "company#12313.user",
            Name = "Test User",
            Description = "Test Description",
            CreatedAt = 1234567890
        };

        var dynamodb = new Mock<IDynamoDBContext>();
        dynamodb.Setup(x => x.LoadAsync<UserMapper>(It.IsAny<string>(), It.IsAny<string>(), default))
            .Returns(Task.FromResult(userMapper));

        var repository = new UserRepository(dynamodb.Object);

        var expected = await repository.FindByUuid(uuid);

        Assert.Equal(expected.Id, uuid);
        Assert.Equal(expected.Description, userMapper.Description);
        Assert.Equal(expected.Name, userMapper.Name);
    }

    [Fact]
    public async void ShouldInsertAnewUserRecord()
    {
        var user = new User(
            Uuid.Factory("b62676be-a6f0-4bba-9ad2-e117826b6b36", "user#0b7b1506-74b7-4a6d-bdbd-1ad250f8c8d6"),
            1234567890,
            "Test User",
            "Test Description"
        );

        var dynamodb = new Mock<IDynamoDBContext>();
        dynamodb.Setup(c => c.SaveAsync(It.IsAny<UserMapper>(), It.IsAny<CancellationToken>()));

        var repository = new UserRepository(dynamodb.Object);

        var expected = await repository.Save(user);

        Assert.Equal(expected.Id, user.Id);
        Assert.Equal(expected.Id.ToString(), user.Id.ToString());
        Assert.Equal(expected.Description, user.Description);
        Assert.Equal(expected.CreatedAt, user.CreatedAt);
        Assert.Equal(expected.GetCreatedFromString(), user.GetCreatedFromString());
    }

    [Fact]
    public async void ShouldUpdateAnInstanceOfTheUser()
    {
        var user = new User(
            Uuid.Factory("b62676be-a6f0-4bba-9ad2-e117826b6b36", "user#0b7b1506-74b7-4a6d-bdbd-1ad250f8c8d6"),
            1234567890,
            "Updated User",
            "Updated Description"
        );

        var dynamodb = new Mock<IDynamoDBContext>();
        dynamodb.Setup(c => c.SaveAsync(It.IsAny<UserMapper>(), It.IsAny<CancellationToken>()));

        var repository = new UserRepository(dynamodb.Object);

        var expected = await repository.Save(user);

        Assert.Equal(expected.Id, user.Id);
        Assert.Equal(expected.Id.ToString(), user.Id.ToString());
        Assert.Equal(expected.Name, user.Name);
        Assert.Equal(expected.Description, user.Description);
        Assert.Equal(expected.CreatedAt, user.CreatedAt);
        Assert.Equal(expected.GetCreatedFromString(), user.GetCreatedFromString());
    }

    [Fact]
    public async void ShouldDeleteAnInstanceOfTheUserClass()
    {
        var uuid = Uuid.Factory("b62676be-a6f0-4bba-9ad2-e117826b6b36", "user#0b7b1506-74b7-4a6d-bdbd-1ad250f8c8d6");

        var dynamodb = new Mock<IDynamoDBContext>();
        dynamodb.Setup(c => c.DeleteAsync("user#1", It.IsAny<CancellationToken>()));
        var repository = new UserRepository(dynamodb.Object);

        var result = await repository.Delete(uuid);

        Assert.True(result);
    }
}
