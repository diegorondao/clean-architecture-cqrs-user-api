using Application.Commands.CreateUser;
using Domain.Entities;
using Domain.Interfaces;
using Domain.ValueObjects;
using Moq;
using Xunit;

namespace Tests.Integration.Application.Commands.CreateUser;

public class CreateUserCommandHandlerTest
{
    [Fact]
    public async void ShouldRegisterOneNewUser()
    {
        var user = new User(
            Uuid.Factory(Guid.NewGuid().ToString(), "user", Guid.NewGuid().ToString()),
            (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            "Name Teste",
            "Description Teste"
        );

        var dynamodb = new Mock<Amazon.DynamoDBv2.DataModel.IDynamoDBContext>();
        dynamodb.Setup(x => x.SaveAsync(It.IsAny<User>(), default));

        var repository = new Mock<IRepository<User>>();
        repository.Setup(x => x.Save(It.IsAny<User>()))
            .Returns(Task.FromResult(user));

        var createUserCommand = new CreateUserCommand("", "Name Teste", "Description Teste");
        var createUserCommandHandler = new CreateUserCommandHandler(repository.Object);

        var expected = await createUserCommandHandler.Handle(createUserCommand, CancellationToken.None);

        Assert.Equal(expected.Id.ToString(), user.Id.Id);
        Assert.Equal(expected.Name, user.Name);
        Assert.Equal(expected.Description, user.Description);
        Assert.Equal(expected.CreatedAt, user.GetCreatedFromString());
    }
}
