using Application.Commands.DeleteUser;
using Application.Validation.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.User;

[ApiController]
[Route("v1/users")]
public class DeleteUserController : ControllerBase
{
    private readonly IMediator mediator;

    public DeleteUserController(IMediator mediator)
    {
        this.mediator = mediator;
    }

    [HttpDelete("{uuid}")]
    public async Task<IActionResult> Handler([FromRoute] string uuid)
    {
        var deleteUserCommand = new DeleteUserCommand(uuid);
        var validationResult = new DeleteUserValidation().Validate(deleteUserCommand);

        if (!validationResult.IsValid)
        {
            return this.BadRequest(validationResult.Errors);
        }

        var output = await this.mediator.Send(deleteUserCommand);

        return this.Ok(output);
    }
}
