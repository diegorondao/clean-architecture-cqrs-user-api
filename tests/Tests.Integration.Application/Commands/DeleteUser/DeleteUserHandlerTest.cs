using Application.Commands.DeleteUser;
using Domain.Entities;
using Domain.Interfaces;
using Moq;
using Xunit;

namespace Tests.Integration.Application.Commands.DeleteUser;

public class DeleteUserHandlerTest
{
    [Fact]
    public async void ShouldDeleteUserByUuid()
    {
        var dynamodb = new Mock<Amazon.DynamoDBv2.DataModel.IDynamoDBContext>();
        dynamodb.Setup(x => x.DeleteAsync<UserMapper>(It.IsAny<string>(), default));

        var repository = new Mock<IRepository<User>>();
        repository.Setup(x => x.Delete(It.IsAny<Domain.ValueObjects.Uuid>()))
            .Returns(Task.FromResult(true));

        var deleteUserCommand = new DeleteUserCommand(Guid.NewGuid().ToString());
        var deleteUserCommandHandler = new DeleteUserCommandHandler(repository.Object);

        var expected = await deleteUserCommandHandler.Handle(deleteUserCommand, CancellationToken.None);

        Assert.IsType<DeleteUserViewModel>(expected);
    }
}
