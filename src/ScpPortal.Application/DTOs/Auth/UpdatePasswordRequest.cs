using System.ComponentModel.DataAnnotations;

namespace ScpPortal.Application.DTOs.Auth;

public sealed class UpdatePasswordRequest : IValidatableObject
{
    [Required]
    public string Token { get; set; } = string.Empty;

    [Required]
    [MinLength(6)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [MinLength(6)]
    public string ConfirmPassword { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (Password != ConfirmPassword)
        {
            yield return new ValidationResult(
                "Passwords do not match.",
                new[] { nameof(ConfirmPassword) });
        }
    }
}