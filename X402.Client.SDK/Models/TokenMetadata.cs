using System.Text.Json.Serialization;

namespace X402.Client.SDK.Models;

/// <summary>
/// Token metadata included in payment requirements.
/// Provides details about the ERC-20 token used for payment.
/// Maps to the Go struct: Metadata
/// </summary>
public record TokenMetadata
{
    /// <summary>
    /// Token symbol (e.g., "USDC", "DAI", "USDT").
    /// Standard ticker symbol for the token.
    /// </summary>
    [JsonPropertyName("tokenSymbol")]
    public required string TokenSymbol { get; init; }

    /// <summary>
    /// Full token name (e.g., "USD Coin", "Dai Stablecoin").
    /// Human-readable name of the token.
    /// </summary>
    [JsonPropertyName("tokenName")]
    public required string TokenName { get; init; }

    /// <summary>
    /// Number of decimal places for the token (e.g., 6 for USDC, 18 for most ERC-20s).
    /// Used to convert human-readable amounts to smallest unit values.
    /// </summary>
    [JsonPropertyName("tokenDecimals")]
    public required int TokenDecimals { get; init; }

    /// <summary>
    /// Validates the token metadata.
    /// </summary>
    /// <returns>ValidationResult indicating whether the metadata is valid.</returns>
    public ValidationResult Validate()
    {
        if (string.IsNullOrWhiteSpace(TokenSymbol))
            return ValidationResult.Error("Token symbol cannot be empty");

        if (string.IsNullOrWhiteSpace(TokenName))
            return ValidationResult.Error("Token name cannot be empty");

        if (TokenDecimals < 0 || TokenDecimals > 18)
            return ValidationResult.Error("Token decimals must be between 0 and 18");

        return ValidationResult.Success;
    }
}

/// <summary>
/// Result of a validation operation.
/// </summary>
public record ValidationResult
{
    /// <summary>
    /// Indicates whether the validation was successful.
    /// </summary>
    public required bool IsValid { get; init; }

    /// <summary>
    /// Error message if validation failed, null otherwise.
    /// </summary>
    public string? ErrorMessage { get; init; }

    /// <summary>
    /// Creates a successful validation result.
    /// </summary>
    public static ValidationResult Success => new() { IsValid = true };

    /// <summary>
    /// Creates a failed validation result with an error message.
    /// </summary>
    /// <param name="errorMessage">The error message describing why validation failed.</param>
    public static ValidationResult Error(string errorMessage) => new() { IsValid = false, ErrorMessage = errorMessage };
}
