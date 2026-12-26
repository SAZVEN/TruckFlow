using Microsoft.AspNetCore.Mvc;

namespace TruckFlow.Api.Controllers;

[ApiController]
[Route("api/health")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            application = "TruckFlow",
            status = "Healthy",
            timestamp = DateTimeOffset.UtcNow
        });
    }
}