
using ScpPortal.Application.DTOs.Auth;
using ScpPortal.Application.Interfaces.Repositories;
using ScpPortal.Application.Interfaces.Security;
using ScpPortal.Domain.Entities;

namespace ScpPortal.Application.Services;

public sealed class AuthService(
    IUserRepository userRepository,
    IUserPasswordHasher passwordHasher,
    IJwtTokenGenerator jwtTokenGenerator)
{

    public async Task<SignupResult> SignupAsync(
        SignupRequest request,
        CancellationToken cancellationToken = default)
    {
        var existingUser = await userRepository.GetByEmailAsync(
            request.Email,
            cancellationToken);

        if (existingUser is not null)
        {
            return SignupResult.DuplicateEmail();
        }

        var user = new User
        {
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            FullName = $"{request.FirstName} {request.LastName}",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        user.Password = passwordHasher.HashPassword(
            user,
            request.Password);

        await userRepository.AddAsync(user, cancellationToken);
        await userRepository.SaveChangesAsync(cancellationToken);

        return SignupResult.Success(new SignupResponse
        {
            Id = user.Id,
            Email = user.Email,
            FullName = user.FullName ?? string.Empty
        });
    }


    public async Task<LoginResult> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByEmailAsync(
            request.Email,
            cancellationToken);

        if (user is null)
        {
            return LoginResult.Failed();
        }

        var verificationResult = passwordHasher.VerifyPassword(
            user,
            user.Password,
            request.Password);

        if (verificationResult == PasswordVerificationStatus.Failed)
        {
            return LoginResult.Failed();
        }

        if (verificationResult == PasswordVerificationStatus.SuccessRehashNeeded)
        {
            user.Password = passwordHasher.HashPassword(user, request.Password);

            await userRepository.SaveChangesAsync(cancellationToken);
        }

        var token = jwtTokenGenerator.GenerateToken(user);

        return LoginResult.Success(token, user.FullName ?? string.Empty);
    }
}
