
using ScpPortal.Domain.Entities;

namespace ScpPortal.Application.Interfaces.Security;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}
