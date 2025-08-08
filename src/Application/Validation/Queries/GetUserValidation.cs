
using Application.Queries.GetUser;
using FluentValidation;

namespace Application.Validation.Queries;

public class GetUserValidation : AbstractValidator<GetUserQuery>
{
    public GetUserValidation()
    {
        RuleFor(x => x.Company)
            .NotEmpty()
            .WithMessage("Company is required")
            .MaximumLength(100)
            .WithMessage("Company must not exceed 100 characters");
    }
}
