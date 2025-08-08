using Application.Queries.GetUser;
using Application.Validation.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.User;

[ApiController]
[Route("v1/users")]
public class GetUserController : ControllerBase
{
    private readonly IMediator mediator;

    public GetUserController(IMediator mediator)
    {
        this.mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> Handler([FromQuery] string company)
    {
        var getUserQuery = new GetUserQuery(company);
        var validationResult = new GetUserValidation().Validate(getUserQuery);

        if (!validationResult.IsValid)
        {
            return this.BadRequest(validationResult.Errors);
        }

        var output = await this.mediator.Send(getUserQuery);

        return this.Ok(output);
    }
}
