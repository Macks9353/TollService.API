using Microsoft.AspNetCore.Mvc;

namespace TollService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "Online",
            service = "TollService.API",
            message = "O microsserviço está funcionando!"
        });
    }
}