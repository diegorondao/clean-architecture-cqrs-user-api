using Application.Commands.UpdateUser;
using Application.Validation.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.User;

[ApiController]
[Route("v1/users")]
public class UpdateUserController : ControllerBase
{
    private readonly IMediator mediator;

    public UpdateUserController(IMediator mediator)
    {
        this.mediator = mediator;
    }

    [HttpPut("{uuid}")]
    public async Task<IActionResult> Handler([FromRoute] string uuid, [FromBody] UpdateUserCommand updateUserCommand)
    {
        updateUserCommand = new UpdateUserCommand(uuid, updateUserCommand.Name, updateUserCommand.Description);
        var validationResult = new UpdateUserValidation().Validate(updateUserCommand);

        if (!validationResult.IsValid)
        {
            return this.BadRequest(validationResult.Errors);
        }

        var output = await this.mediator.Send(updateUserCommand);

        return this.Ok(output);
    }
}
