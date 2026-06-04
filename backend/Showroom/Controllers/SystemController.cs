using Microsoft.AspNetCore.Mvc;
using Showroom.DTOs;

namespace Showroom.Controllers;

[ApiController]
[Route("api/system")]
public sealed class SystemController(IHostEnvironment hostEnvironment) : ControllerBase
{
    [HttpGet("health")]
    [ProducesResponseType<SystemHealthResponseDto>(StatusCodes.Status200OK)]
    public ActionResult<SystemHealthResponseDto> GetHealth()
    {
        return Ok(new SystemHealthResponseDto(
            Status: "ok",
            Environment: hostEnvironment.EnvironmentName,
            Application: "Showroom API",
            TimestampUtc: DateTimeOffset.UtcNow));
    }
}
