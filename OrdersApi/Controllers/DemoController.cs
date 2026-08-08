using Microsoft.AspNetCore.Mvc;

namespace OrdersApi.Controllers;

[ApiController]
[Route("api/demo")]
public class DemoController : ControllerBase
{
    [HttpGet("boom")]
    public IActionResult Boom()
    {
        throw new Exception("boom");
    }
}
