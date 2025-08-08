using Domain.Entities;
using Domain.Interfaces;
using Domain.ValueObjects;
using MediatR;

namespace Application.Commands.UpdateUser;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UpdateUserViewModel>
{
    private readonly IRepository<User> repository;
    public UpdateUserCommandHandler(IRepository<User> user)
    {
        this.repository = user;
    }

    public async Task<UpdateUserViewModel> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var uuid = Uuid.Factory(request.Uuid);

        var user = await this.repository.FindByUuid(uuid);

        user.Name = request.Name;
        user.Description = request.Description;

        var updatedUser = await this.repository.Save(user);

        return new UpdateUserViewModel(
            updatedUser.Id.Id,
            updatedUser.Name,
            updatedUser.Description,
            updatedUser.GetCreatedFromString()
        );
    }
}
