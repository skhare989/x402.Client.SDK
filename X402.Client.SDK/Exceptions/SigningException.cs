namespace X402.Client.SDK.Exceptions;

/// <summary>
/// Exception thrown when EIP-712 payment signing fails.
/// This indicates a cryptographic error during the signing process.
/// </summary>
public class SigningException : X402Exception
{
    /// <summary>
    /// Initializes a new instance of the SigningException class.
    /// </summary>
    public SigningException()
        : base("Payment signing failed")
    {
    }

    /// <summary>
    /// Initializes a new instance of the SigningException class with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public SigningException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the SigningException class with a specified error message
    /// and a reference to the inner exception that is the cause of this exception.
    /// </summary>
    /// <param name="message">The error message that explains the reason for the exception.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public SigningException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
