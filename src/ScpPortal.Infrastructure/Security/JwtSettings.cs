
namespace ScpPortal.Infrastructure.Security;

public sealed class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Secret { get; set; } = string.Empty;

    public int ExpirationDays { get; set; } = 30;
}
