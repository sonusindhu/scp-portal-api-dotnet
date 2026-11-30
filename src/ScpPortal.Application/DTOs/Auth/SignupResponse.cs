
namespace ScpPortal.Application.DTOs.Auth;

public sealed class SignupResponse
{
    public int Id { get; set; }

    public string Email { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;
}
