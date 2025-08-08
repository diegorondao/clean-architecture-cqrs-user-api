using Domain.Entities;
using Domain.Interfaces;
using Domain.ValueObjects;
using MediatR;

namespace Application.Commands.CreateUser;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, CreateUserViewModel>
{
    private readonly IRepository<User> repository;
    public CreateUserCommandHandler(IRepository<User> user)
    {
        this.repository = user;
    }

    public async Task<CreateUserViewModel> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var entity = new User(
            Uuid.Factory(request.Company, "user", Guid.NewGuid().ToString()),
            (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            request.Name,
            request.Description
        );

        var user = await this.repository.Save(entity);

        return new CreateUserViewModel(
            user.Id.Id,
            user.Name,
            user.Description,
            user.GetCreatedFromString()
        );
    }
}
