namespace X402.Client.SDK.Exceptions;

/// <summary>
/// Base exception class for all x402 SDK exceptions.
/// All custom exceptions in the SDK inherit from this class.
/// </summary>
public class X402Exception : Exception
{
    /// <summary>
    /// Initializes a new instance of the X402Exception class.
    /// </summary>
    public X402Exception()
        : base("An error occurred in the x402 SDK")
    {
    }

    /// <summary>
    /// Initializes a new instance of the X402Exception class with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public X402Exception(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the X402Exception class with a specified error message
    /// and a reference to the inner exception that is the cause of this exception.
    /// </summary>
    /// <param name="message">The error message that explains the reason for the exception.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public X402Exception(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
