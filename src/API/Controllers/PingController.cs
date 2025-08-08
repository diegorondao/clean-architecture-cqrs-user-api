using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[Route("v1/[controller]")]
public class Ping : Controller
{
    [Produces("application/json")]
    public IActionResult Index()
    {
        return this.Ok(DateTime.Now);
    }

}
