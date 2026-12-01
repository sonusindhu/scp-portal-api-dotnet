
namespace ScpPortal.Application.DTOs.Auth;

public sealed class UserProfileResponse
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? FullName { get; set; }

    public bool? IsSuperAdmin { get; set; }
    public bool? IsAdmin { get; set; }

    public string? UserImage { get; set; }
    public string? JobTitle { get; set; }
    public string? Department { get; set; }
    public string? Location { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Extension { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
