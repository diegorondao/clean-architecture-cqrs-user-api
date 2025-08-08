
using Application.Queries.GetUserByUuid;
using FluentValidation;

namespace Application.Validation.Queries;

public class GetUserByUuidValidation : AbstractValidator<GetUserByUuidQuery>
{
    public GetUserByUuidValidation()
    {
        RuleFor(x => x.Uuid)
            .NotEmpty()
            .WithMessage("Uuid is required")
            .Must(uuid => Guid.TryParse(uuid, out _))
            .WithMessage("Uuid must be a valid GUID");
    }
}
