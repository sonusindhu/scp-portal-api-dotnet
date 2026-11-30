
namespace ScpPortal.Application.DTOs.Auth;

public sealed class SignupResult
{
    public bool Succeeded { get; private set; }

    public bool EmailAlreadyExists { get; private set; }

    public SignupResponse? Data { get; private set; }

    public static SignupResult Success(SignupResponse data)
    {
        return new SignupResult
        {
            Succeeded = true,
            Data = data
        };
    }

    public static SignupResult DuplicateEmail()
    {
        return new SignupResult
        {
            EmailAlreadyExists = true
        };
    }
}
