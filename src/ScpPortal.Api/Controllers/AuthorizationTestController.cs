
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ScpPortal.Api.Controllers;

[ApiController]
[Route("api/authorization-test")]
public sealed class AuthorizationTestController : ControllerBase
{
    [Authorize]
    [HttpGet("authenticated")]
    public IActionResult Authenticated()
    {
        return Ok(new
        {
            message = "Authenticated access granted."
        });
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpGet("admin")]
    public IActionResult Admin()
    {
        return Ok(new
        {
            message = "Admin access granted."
        });
    }

    [Authorize(Policy = "SuperAdminOnly")]
    [HttpGet("super-admin")]
    public IActionResult SuperAdmin()
    {
        return Ok(new
        {
            message = "SuperAdmin access granted."
        });
    }
}
