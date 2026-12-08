namespace AnonChat.SecurityInterop;

public sealed class SecurityCoreLoadException : Exception
{
    public SecurityCoreLoadException(string message)
        : base(message)
    {
    }

    public SecurityCoreLoadException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
