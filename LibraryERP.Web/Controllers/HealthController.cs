using Microsoft.AspNetCore.Mvc;

namespace LibraryERP.Web.Controllers;

[ApiController]
[Route("api/v1/health")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "Healthy",
            service = "LibraryERP.Web",
            timestampUtc = DateTime.UtcNow
        });
    }
}
