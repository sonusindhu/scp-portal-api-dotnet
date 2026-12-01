
using ScpPortal.Application.DTOs.Auth;
using ScpPortal.Application.Interfaces.Repositories;
using ScpPortal.Application.Interfaces.Security;
using ScpPortal.Domain.Entities;
using System.Security.Cryptography;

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

    public async Task<SendPasswordResult> SendPasswordAsync(
        SendPasswordRequest request,
        CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByEmailAsync(
            request.Email,
            cancellationToken);

        if (user is null)
        {
            return SendPasswordResult.EmailNotFound();
        }

        var resetToken = Convert.ToHexString(
            RandomNumberGenerator.GetBytes(32)
        ).ToLowerInvariant();

        user.PasswordResetToken = resetToken;

        user.PasswordResetTokenExpiresAt =
            DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeMilliseconds();

        await userRepository.SaveChangesAsync(cancellationToken);

        return SendPasswordResult.Success(resetToken);
    }

    public async Task<UpdatePasswordResult> UpdatePasswordAsync(
        UpdatePasswordRequest request,
        CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByPasswordResetTokenAsync(
            request.Token,
            cancellationToken);

        if (user is null)
        {
            return UpdatePasswordResult.Failed();
        }

        var currentTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        if (user.PasswordResetTokenExpiresAt is null ||
            user.PasswordResetTokenExpiresAt <= currentTime)
        {
            return UpdatePasswordResult.Failed();
        }

        user.Password = passwordHasher.HashPassword(
            user,
            request.Password);

        // A reset token must only be usable once.
        user.PasswordResetToken = null;
        user.PasswordResetTokenExpiresAt = null;

        await userRepository.SaveChangesAsync(cancellationToken);

        return UpdatePasswordResult.Success();
    }


    public async Task<UserProfileResponse?> GetUserProfileAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByIdAsync(
            userId,
            cancellationToken);

        if (user is null)
        {
            return null;
        }

        return new UserProfileResponse
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            FullName = user.FullName,
            IsSuperAdmin = user.IsSuperAdmin,
            IsAdmin = user.IsAdmin,
            UserImage = user.UserImage,
            JobTitle = user.JobTitle,
            Department = user.Department,
            Location = user.Location,
            PhoneNumber = user.PhoneNumber,
            Extension = user.Extension,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        };
    }

}
