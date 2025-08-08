using MediatR;

namespace Application.Commands.CreateUser;

public class CreateUserCommand : IRequest<CreateUserViewModel>
{
    public CreateUserCommand(string company, string name, string description)
    {
        this.Company = company;
        this.Name = name;
        this.Description = description;
    }

    public string Company { get; private set; }

    public string Name { get; private set; }

    public string Description { get; private set; }

}
