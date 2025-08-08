using Application.Queries.GetUserByUuid;
using Domain.Exceptions;
using Domain.ValueObjects;
using Infrastructure.Repositories.Dynamodb;
using Moq;
using Xunit;

namespace Tests.Integration.Application.Queries.GetUserByUuid;

public class GetUserByUuidHandlerTest
{
    [Fact]
    public async void ShouldGetUserByUuid()
    {
        var myUuid = Guid.NewGuid().ToString();
        var myPK = Uuid.Factory(Guid.NewGuid().ToString(), "user", myUuid);

        var userMapper = new UserMapper
        {
            Pk = myPK.ToString(),
            Sk = "company#12313.user",
            Name = "Name Teste",
            Description = "Description Teste",
            CreatedAt = 1658502684
        };

        var dynamodb = new Mock<Amazon.DynamoDBv2.DataModel.IDynamoDBContext>();
        dynamodb.Setup(x => x.LoadAsync<UserMapper>(It.IsAny<string>(), It.IsAny<string>(), default))
            .Returns(Task.FromResult(userMapper));

        var getUserByUuidQuery = new GetUserByUuidQuery(myUuid);
        var getUserByUuidQueryHandler = new GetUserByUuidQueryHandler(dynamodb.Object);

        var expected = await getUserByUuidQueryHandler.Handle(getUserByUuidQuery, CancellationToken.None);

        Assert.Equal(expected.Name, userMapper.Name);
        Assert.Equal(expected.Description, userMapper.Description);
    }

    [Fact]
    public async void ShouldThrowNotFoundExceptionWhenUserNotFound()
    {
        var myId = Guid.NewGuid().ToString();

        var dynamodb = new Mock<Amazon.DynamoDBv2.DataModel.IDynamoDBContext>();
        dynamodb.Setup(x => x.LoadAsync<UserMapper>(It.IsAny<string>(), It.IsAny<string>(), default));

        var getUserByUuidQuery = new GetUserByUuidQuery(myId);
        var getUserByUuidQueryHandler = new GetUserByUuidQueryHandler(dynamodb.Object);

        var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
            return getUserByUuidQueryHandler.Handle(getUserByUuidQuery, CancellationToken.None));

        Assert.Equal($"User {myId} not found", exception.Message);
    }
}
