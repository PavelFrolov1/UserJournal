namespace UserJournal.Exceptions;

/// <summary>
/// Base secure exception — details are safe to expose to the client.
/// </summary>
public class SecureException : Exception
{
    public SecureException(string message) : base(message) { }
    public SecureException(string message, Exception innerException) : base(message, innerException) { }

    public virtual string TypeName => "Secure";
}
