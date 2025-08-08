using Application.Commands.CreateUser;
using Application.Validation.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.User;

[ApiController]
[Route("v1/users")]
public class CreateUserController : ControllerBase
{
    private readonly IMediator mediator;

    public CreateUserController(IMediator mediator)
    {
        this.mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Handler([FromBody] CreateUserCommand createUserCommand)
    {
        var validationResult = new CreateUserValidation().Validate(createUserCommand);

        if (!validationResult.IsValid)
        {
            return this.BadRequest(validationResult.Errors);
        }

        var output = await this.mediator.Send(createUserCommand);

        return this.CreatedAtAction(nameof(GetUserController.Handler), "GetUser", new { createUserCommand.Company }, output);
    }
}
