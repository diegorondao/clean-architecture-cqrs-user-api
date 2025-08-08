
using Application.Commands.DeleteUser;
using FluentValidation;

namespace Application.Validation.Commands;

public class DeleteUserValidation : AbstractValidator<DeleteUserCommand>
{
    public DeleteUserValidation()
    {
        RuleFor(x => x.Uuid)
            .NotEmpty()
            .WithMessage("Uuid is required")
            .Must(uuid => Guid.TryParse(uuid, out _))
            .WithMessage("Uuid must be a valid GUID");
    }
}
