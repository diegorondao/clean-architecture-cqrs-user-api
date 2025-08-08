using Application.Commands.UpdateUser;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces;
using Domain.ValueObjects;
using Moq;
using Xunit;

namespace Tests.Integration.Application.Commands.UpdateUser;

public class UpdateUserCommandHandlerTest
{
    [Fact]
    public async void ShouldUpdateUser()
    {
        var myCompany = Guid.NewGuid().ToString();
        var myUuid = Guid.NewGuid().ToString();

        var user = new User(
            Uuid.Factory(myCompany, "user", myUuid),
            (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            "name teste",
            "name teste"
        );

        var dynamodb = new Mock<Amazon.DynamoDBv2.DataModel.IDynamoDBContext>();
        var repository = new Mock<IRepository<User>>();
        repository.Setup(x => x.FindByUuid(It.IsAny<Uuid>()))
            .Returns(Task.FromResult(user));
        repository.Setup(x => x.Save(It.IsAny<User>()))
            .Returns(Task.FromResult(user));

        var updateUserCommand = new UpdateUserCommand(myUuid, "name teste", "name teste");
        var updateUserCommandHandler = new UpdateUserCommandHandler(repository.Object);

        var expected = await updateUserCommandHandler.Handle(updateUserCommand, CancellationToken.None);

        Assert.Equal(expected.Name, user.Name);
        Assert.Equal(expected.Description, user.Description);
    }

    [Fact]
    public async void ShouldThrowNotFoundExceptionWhenUserNotFound()
    {
        var myId = Guid.NewGuid().ToString();

        var dynamodb = new Mock<Amazon.DynamoDBv2.DataModel.IDynamoDBContext>();
        var repository = new Mock<IRepository<User>>();
        repository.Setup(x => x.FindByUuid(It.IsAny<Uuid>())).Throws(new NotFoundException($"User {myId} not found"));

        var updateUserCommand = new UpdateUserCommand(myId, "name teste", "name teste");
        var updateUserCommandHandler = new UpdateUserCommandHandler(repository.Object);

        var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
            return updateUserCommandHandler.Handle(updateUserCommand, CancellationToken.None));

        Assert.Equal($"User {myId} not found", exception.Message);
    }
}
