
using Microsoft.AspNetCore.Mvc;
using ScpPortal.Application.DTOs.Auth;
using ScpPortal.Application.Services;

namespace ScpPortal.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(
    AuthService authService) : ControllerBase
{
    [HttpPost("signup")]
    public async Task<IActionResult> Signup(
        [FromBody] SignupRequest request,
        CancellationToken cancellationToken)
    {
        var result = await authService.SignupAsync(
            request,
            cancellationToken);

        if (result.EmailAlreadyExists)
        {
            return Conflict(new
            {
                status = false,
                message = "Email already exists."
            });
        }

        return StatusCode(StatusCodes.Status201Created, new
        {
            status = true,
            message = "User has been successfully created.",
            data = result.Data
        });
    }



    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await authService.LoginAsync(
            request,
            cancellationToken);

        if (!result.Succeeded)
        {
            return Unauthorized(new
            {
                status = false,
                message = "Please enter valid email/password"
            });
        }

        return Ok(new
        {
            status = true,
            message = "User logged in successfully.",
            data = new
            {
                token = result.Token,
                fullName = result.FullName
            }
        });
    }


}
