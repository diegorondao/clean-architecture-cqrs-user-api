using MediatR;

namespace Application.Commands.DeleteUser;

public class DeleteUserCommand : IRequest<DeleteUserViewModel>
{
    public DeleteUserCommand(string uuid)
    {
        this.Uuid = uuid;
    }

    public string Uuid { get; private set; }

}
