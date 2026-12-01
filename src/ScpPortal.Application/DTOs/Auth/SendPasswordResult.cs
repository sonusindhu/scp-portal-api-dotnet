namespace ScpPortal.Application.DTOs.Auth;

public sealed class SendPasswordResult
{
    public bool EmailExists { get; private set; }
    public string? Token { get; private set; }

    public static SendPasswordResult Success(string token)
    {
        return new SendPasswordResult
        {
            EmailExists = true,
            Token = token
        };
    }

    public static SendPasswordResult EmailNotFound()
    {
        return new SendPasswordResult
        {
            EmailExists = false
        };
    }
}