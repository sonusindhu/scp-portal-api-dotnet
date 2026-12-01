using System.ComponentModel.DataAnnotations;

namespace ScpPortal.Application.DTOs.Auth;

public sealed class SendPasswordRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}