using System.Text.Json.Serialization;

namespace X402.Client.SDK.Models;

/// <summary>
/// Payment verification response from X-PAYMENT-RESPONSE header.
/// Returned by the server after verifying and settling a payment.
/// Maps to the Go struct: PaymentResponse
/// </summary>
public record PaymentResponse
{
    /// <summary>
    /// Blockchain transaction hash.
    /// The on-chain transaction ID that can be used to verify the payment on a block explorer.
    /// </summary>
    [JsonPropertyName("transactionHash")]
    public required string TransactionHash { get; init; }

    /// <summary>
    /// Payment status (e.g., "settled", "pending").
    /// Indicates whether the payment has been confirmed on the blockchain.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>
    /// Human-readable message (e.g., "Payment verified and settled").
    /// Provides additional context about the payment status.
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message { get; init; }

    /// <summary>
    /// Validates the payment response.
    /// </summary>
    /// <returns>ValidationResult indicating whether the response is valid.</returns>
    public ValidationResult Validate()
    {
        if (!IsValidTransactionHash(TransactionHash))
            return ValidationResult.Error("TransactionHash must be a valid Ethereum transaction hash");

        if (string.IsNullOrWhiteSpace(Status))
            return ValidationResult.Error("Status cannot be empty");

        if (string.IsNullOrWhiteSpace(Message))
            return ValidationResult.Error("Message cannot be empty");

        return ValidationResult.Success;
    }

    private static bool IsValidTransactionHash(string hash) =>
        !string.IsNullOrWhiteSpace(hash) &&
        hash.StartsWith("0x") &&
        hash.Length == 66 &&
        hash[2..].All(c => char.IsAsciiHexDigit(c));
}
