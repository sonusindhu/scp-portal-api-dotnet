namespace ScpPortal.Application.DTOs.Auth;

public sealed class LoginResult
{
    public bool Succeeded { get; private set; }
    public string? Token { get; private set; }
    public string? FullName { get; private set; }

    public static LoginResult Success(string token, string fullName)
    {
        return new LoginResult
        {
            Succeeded = true,
            Token = token,
            FullName = fullName
        };
    }

    public static LoginResult Failed()
    {
        return new LoginResult
        {
            Succeeded = false
        };
    }
}