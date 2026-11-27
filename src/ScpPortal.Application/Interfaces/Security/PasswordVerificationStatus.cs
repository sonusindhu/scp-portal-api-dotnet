
using ScpPortal.Domain.Entities;

namespace ScpPortal.Application.Interfaces.Security;

public interface IUserPasswordHasher
{
    string HashPassword(User user, string password);

    PasswordVerificationStatus VerifyPassword(
        User user,
        string hashedPassword,
        string providedPassword);
}
