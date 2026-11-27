
using Microsoft.AspNetCore.Identity;
using ScpPortal.Application.Interfaces.Security;
using ScpPortal.Domain.Entities;

namespace ScpPortal.Infrastructure.Security;

public sealed class IdentityPasswordHasher(
    IPasswordHasher<User> passwordHasher) : IUserPasswordHasher
{
    public string HashPassword(User user, string password)
    {
        return passwordHasher.HashPassword(user, password);
    }

    public PasswordVerificationStatus VerifyPassword(
        User user,
        string hashedPassword,
        string providedPassword)
    {
        var result = passwordHasher.VerifyHashedPassword(
            user,
            hashedPassword,
            providedPassword);

        return result switch
        {
            PasswordVerificationResult.Success =>
                PasswordVerificationStatus.Success,

            PasswordVerificationResult.SuccessRehashNeeded =>
                PasswordVerificationStatus.SuccessRehashNeeded,

            _ => PasswordVerificationStatus.Failed
        };
    }
}
