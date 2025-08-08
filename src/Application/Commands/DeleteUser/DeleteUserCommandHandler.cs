using Domain.Entities;
using Domain.Interfaces;
using Domain.ValueObjects;
using MediatR;

namespace Application.Commands.DeleteUser;

public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, DeleteUserViewModel>
{
    private readonly IRepository<User> repository;
    public DeleteUserCommandHandler(IRepository<User> user)
    {
        this.repository = user;
    }

    public async Task<DeleteUserViewModel> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var uuid = Uuid.Factory(request.Uuid);

        await this.repository.Delete(uuid);

        return new DeleteUserViewModel("User deleted successfully");
    }
}
