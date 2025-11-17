using System.Text.Json.Serialization;

namespace X402.Client.SDK.Models;

/// <summary>
/// Represents a payment requirement returned in a 402 response.
/// Contains all the information needed to construct and sign a payment.
/// Maps to the Go struct: PaymentRequirements
/// </summary>
public record PaymentRequirement
{
    /// <summary>
    /// Protocol version (currently 1).
    /// Future versions may introduce breaking changes to the payment format.
    /// </summary>
    [JsonPropertyName("x402Version")]
    public required int X402Version { get; init; }

    /// <summary>
    /// Payment scheme (e.g., "eip3009").
    /// Determines how the payment is signed and submitted.
    /// </summary>
    [JsonPropertyName("scheme")]
    public required string Scheme { get; init; }

    /// <summary>
    /// Blockchain network (e.g., "base-sepolia", "ethereum-mainnet").
    /// Identifies which blockchain to use for the payment.
    /// </summary>
    [JsonPropertyName("network")]
    public required string Network { get; init; }

    /// <summary>
    /// Maximum payment amount required (in token units as string, e.g., "0.0001").
    /// Represented as a decimal string for human readability.
    /// </summary>
    [JsonPropertyName("maxAmountRequired")]
    public required string MaxAmountRequired { get; init; }

    /// <summary>
    /// API resource path being requested (e.g., "/v1/joke").
    /// The endpoint this payment grants access to.
    /// </summary>
    [JsonPropertyName("resource")]
    public required string Resource { get; init; }

    /// <summary>
    /// Human-readable description of the payment (e.g., "Get a programming joke").
    /// Helps users understand what they're paying for.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description { get; init; }

    /// <summary>
    /// Response content type (e.g., "application/json").
    /// The MIME type of the response that will be returned after payment.
    /// </summary>
    [JsonPropertyName("mimeType")]
    public required string MimeType { get; init; }

    /// <summary>
    /// Ethereum address to receive the payment.
    /// The merchant or service provider's wallet address.
    /// </summary>
    [JsonPropertyName("recipient")]
    public required string Recipient { get; init; }

    /// <summary>
    /// Unix timestamp when payment expires (seconds since epoch).
    /// Payments cannot be used after this time.
    /// </summary>
    [JsonPropertyName("validBefore")]
    public required long ValidBefore { get; init; }

    /// <summary>
    /// ERC-20 token contract address.
    /// The token that must be used for this payment.
    /// </summary>
    [JsonPropertyName("assetContract")]
    public required string AssetContract { get; init; }

    /// <summary>
    /// Token metadata (symbol, name, decimals).
    /// Provides details about the payment token.
    /// </summary>
    [JsonPropertyName("metadata")]
    public required TokenMetadata Metadata { get; init; }

    /// <summary>
    /// Optional JSON schema for response format.
    /// Describes the structure of the API response (if provided).
    /// </summary>
    [JsonPropertyName("outputSchema")]
    public Dictionary<string, object>? OutputSchema { get; init; }

    /// <summary>
    /// Validates the payment requirement.
    /// </summary>
    /// <returns>ValidationResult indicating whether the payment requirement is valid.</returns>
    public ValidationResult Validate()
    {
        if (X402Version != 1)
            return ValidationResult.Error("Unsupported x402 version (only version 1 is supported)");

        if (string.IsNullOrWhiteSpace(Scheme))
            return ValidationResult.Error("Scheme cannot be empty");

        if (string.IsNullOrWhiteSpace(Network))
            return ValidationResult.Error("Network cannot be empty");

        if (!IsValidDecimalAmount(MaxAmountRequired))
            return ValidationResult.Error("MaxAmountRequired must be a valid positive decimal number");

        if (string.IsNullOrWhiteSpace(Resource))
            return ValidationResult.Error("Resource cannot be empty");

        if (!IsValidEthereumAddress(Recipient))
            return ValidationResult.Error("Recipient must be a valid Ethereum address");

        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        if (ValidBefore < now)
            return ValidationResult.Error("Payment requirement has expired");

        if (!IsValidEthereumAddress(AssetContract))
            return ValidationResult.Error("AssetContract must be a valid Ethereum address");

        var metadataValidation = Metadata.Validate();
        if (!metadataValidation.IsValid)
            return metadataValidation;

        return ValidationResult.Success;
    }

    private static bool IsValidEthereumAddress(string address) =>
        !string.IsNullOrWhiteSpace(address) &&
        address.StartsWith("0x") &&
        address.Length == 42 &&
        address[2..].All(c => char.IsAsciiHexDigit(c));

    private static bool IsValidDecimalAmount(string value) =>
        !string.IsNullOrWhiteSpace(value) &&
        decimal.TryParse(value, out var amount) &&
        amount > 0;
}
