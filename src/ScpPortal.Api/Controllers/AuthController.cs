
using Microsoft.AspNetCore.Mvc;
using ScpPortal.Application.DTOs.Auth;
using ScpPortal.Application.Services;
using Microsoft.AspNetCore.Authorization;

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


    [HttpPost("send-password")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SendPassword(
        [FromBody] SendPasswordRequest request,
        CancellationToken cancellationToken)
    {
        var result = await authService.SendPasswordAsync(
            request,
            cancellationToken);

        if (!result.EmailExists)
        {
            return Ok(new
            {
                status = true,
                message = "If the email exists, password reset instructions have been sent."
            });
        }

        return Ok(new
        {
            status = true,
            message = "Password reset token generated successfully.",
            data = new
            {
                token = result.Token
            }
        });
    }


    [HttpPost("update-password")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdatePassword(
        [FromBody] UpdatePasswordRequest request,
        CancellationToken cancellationToken)
    {
        var result = await authService.UpdatePasswordAsync(
            request,
            cancellationToken);

        if (!result.Succeeded)
        {
            return BadRequest(new
            {
                status = false,
                message = "Invalid or expired password reset token."
            });
        }

        return Ok(new
        {
            status = true,
            message = "Password has been updated successfully."
        });
    }

    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCurrentUser(
        CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirst("id")?.Value;

        if (!int.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        var profile = await authService.GetUserProfileAsync(
            userId,
            cancellationToken);

        if (profile is null)
        {
            return NotFound(new
            {
                status = false,
                message = "User not found."
            });
        }

        return Ok(new
        {
            status = true,
            data = profile
        });
    }


}
