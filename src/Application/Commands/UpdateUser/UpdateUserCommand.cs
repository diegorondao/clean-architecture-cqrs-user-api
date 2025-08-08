using MediatR;

namespace Application.Commands.UpdateUser;

public class UpdateUserCommand : IRequest<UpdateUserViewModel>
{
    public UpdateUserCommand(string uuid, string name, string description)
    {
        this.Uuid = uuid;
        this.Name = name;
        this.Description = description;
    }

    public string Uuid { get; private set; }

    public string Name { get; private set; }

    public string Description { get; private set; }

}
