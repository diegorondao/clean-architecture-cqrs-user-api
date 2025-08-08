
using Application.Commands.CreateUser;
using FluentValidation;

namespace Application.Validation.Commands;

public class CreateUserValidation : AbstractValidator<CreateUserCommand>
{
    public CreateUserValidation()
    {
        RuleFor(x => x.Company)
            .NotEmpty()
            .WithMessage("Company is required")
            .MaximumLength(100)
            .WithMessage("Company must not exceed 100 characters");

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Name is required")
            .MaximumLength(100)
            .WithMessage("Name must not exceed 100 characters");

        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage("Description is required")
            .MaximumLength(500)
            .WithMessage("Description must not exceed 500 characters");
    }
}
