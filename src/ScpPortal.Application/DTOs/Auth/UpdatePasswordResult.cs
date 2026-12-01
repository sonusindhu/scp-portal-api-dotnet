namespace ScpPortal.Application.DTOs.Auth;

public sealed class UpdatePasswordResult
{
    public bool Succeeded { get; private set; }

    public static UpdatePasswordResult Success()
    {
        return new UpdatePasswordResult { Succeeded = true };
    }

    public static UpdatePasswordResult Failed()
    {
        return new UpdatePasswordResult { Succeeded = false };
    }
}