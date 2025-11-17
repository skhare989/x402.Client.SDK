using System.Text.Json.Serialization;

namespace X402.Client.SDK.Models;

/// <summary>
/// EIP-3009 TransferWithAuthorization data structure (unsigned).
/// This is the message that gets signed with EIP-712 to create a payment authorization.
/// Represents the intent to transfer tokens from one address to another.
/// </summary>
public record Eip3009Transfer
{
    /// <summary>
    /// Payer's wallet address (the address authorizing the transfer).
    /// This is the address that owns the tokens being transferred.
    /// </summary>
    [JsonPropertyName("from")]
    public required string From { get; init; }

    /// <summary>
    /// Recipient address (payment receiver).
    /// The address that will receive the tokens.
    /// </summary>
    [JsonPropertyName("to")]
    public required string To { get; init; }

    /// <summary>
    /// Amount in smallest token unit (e.g., "100" for 0.0001 USDC with 6 decimals).
    /// Represented as a string to preserve precision and avoid floating point errors.
    /// </summary>
    [JsonPropertyName("value")]
    public required string Value { get; init; }

    /// <summary>
    /// Unix timestamp - transfer valid after this time (0 = valid immediately).
    /// Prevents the authorization from being used before a specific time.
    /// </summary>
    [JsonPropertyName("validAfter")]
    public required long ValidAfter { get; init; }

    /// <summary>
    /// Unix timestamp - transfer expires after this time.
    /// Prevents the authorization from being used after expiration.
    /// </summary>
    [JsonPropertyName("validBefore")]
    public required long ValidBefore { get; init; }

    /// <summary>
    /// Random 32-byte nonce (hex string with 0x prefix, 66 characters total).
    /// Ensures each authorization is unique and prevents replay attacks.
    /// </summary>
    [JsonPropertyName("nonce")]
    public required string Nonce { get; init; }

    /// <summary>
    /// Validates the transfer data.
    /// </summary>
    /// <returns>ValidationResult indicating whether the transfer is valid.</returns>
    public ValidationResult Validate()
    {
        if (!IsValidEthereumAddress(From))
            return ValidationResult.Error("From must be a valid Ethereum address");

        if (!IsValidEthereumAddress(To))
            return ValidationResult.Error("To must be a valid Ethereum address");

        if (!IsValidAmount(Value))
            return ValidationResult.Error("Value must be a positive integer string");

        if (ValidAfter < 0)
            return ValidationResult.Error("ValidAfter cannot be negative");

        if (ValidBefore <= 0)
            return ValidationResult.Error("ValidBefore must be positive");

        if (ValidBefore <= ValidAfter)
            return ValidationResult.Error("ValidBefore must be greater than ValidAfter");

        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        if (ValidBefore < now)
            return ValidationResult.Error("Payment has expired");

        if (!IsValidNonce(Nonce))
            return ValidationResult.Error("Nonce must be a 32-byte hex string (66 characters with 0x prefix)");

        return ValidationResult.Success;
    }

    private static bool IsValidEthereumAddress(string address) =>
        !string.IsNullOrWhiteSpace(address) &&
        address.StartsWith("0x") &&
        address.Length == 42 &&
        address[2..].All(c => char.IsAsciiHexDigit(c));

    private static bool IsValidAmount(string value) =>
        !string.IsNullOrWhiteSpace(value) &&
        value.All(char.IsDigit) &&
        System.Numerics.BigInteger.TryParse(value, out var amount) &&
        amount > 0;

    private static bool IsValidNonce(string nonce) =>
        !string.IsNullOrWhiteSpace(nonce) &&
        nonce.StartsWith("0x") &&
        nonce.Length == 66 &&
        nonce[2..].All(c => char.IsAsciiHexDigit(c));
}
