using Application.Queries.GetUserByUuid;
using Application.Validation.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.User;

[ApiController]
[Route("v1/users")]
public class GetUserByUuidController : ControllerBase
{
    private readonly IMediator mediator;

    public GetUserByUuidController(IMediator mediator)
    {
        this.mediator = mediator;
    }

    [HttpGet("{uuid}")]
    public async Task<IActionResult> Handler([FromRoute] string uuid)
    {
        var getUserByUuidQuery = new GetUserByUuidQuery(uuid);
        var validationResult = new GetUserByUuidValidation().Validate(getUserByUuidQuery);

        if (!validationResult.IsValid)
        {
            return this.BadRequest(validationResult.Errors);
        }

        var output = await this.mediator.Send(getUserByUuidQuery);

        return this.Ok(output);
    }
}
