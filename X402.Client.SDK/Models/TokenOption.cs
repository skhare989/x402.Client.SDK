using System.Text.Json.Serialization;

namespace X402.Client.SDK.Models;

/// <summary>
/// Represents a token that can be used for payment.
/// Used by TokenSelector to choose which token to pay with when multiple options are available.
/// Maps to the Go struct: AcceptedToken
/// </summary>
public record TokenOption
{
    /// <summary>
    /// Blockchain network (e.g., "base-sepolia", "ethereum-mainnet").
    /// </summary>
    [JsonPropertyName("network")]
    public required string Network { get; init; }

    /// <summary>
    /// Token contract address (e.g., "0x036CbD53842c5426634e7929541eC2318f3dCF7e").
    /// The ERC-20 contract address for this token on the specified network.
    /// </summary>
    [JsonPropertyName("assetContract")]
    public required string AssetContract { get; init; }

    /// <summary>
    /// Token symbol (e.g., "USDC", "DAI").
    /// </summary>
    [JsonPropertyName("symbol")]
    public required string Symbol { get; init; }

    /// <summary>
    /// Full token name (e.g., "USD Coin").
    /// </summary>
    [JsonPropertyName("tokenName")]
    public required string TokenName { get; init; }

    /// <summary>
    /// Number of decimal places (e.g., 6 for USDC, 18 for most ERC-20s).
    /// </summary>
    [JsonPropertyName("tokenDecimals")]
    public required int TokenDecimals { get; init; }

    /// <summary>
    /// Payment recipient address.
    /// The address that will receive the payment.
    /// </summary>
    [JsonPropertyName("recipient")]
    public required string Recipient { get; init; }

    /// <summary>
    /// User's balance in this token (populated by balance checker).
    /// Represented in human-readable format (e.g., "10.50" for 10.5 USDC).
    /// </summary>
    [JsonPropertyName("balance")]
    public decimal Balance { get; init; }

    /// <summary>
    /// Validates the token option.
    /// </summary>
    /// <returns>ValidationResult indicating whether the token option is valid.</returns>
    public ValidationResult Validate()
    {
        if (string.IsNullOrWhiteSpace(Network))
            return ValidationResult.Error("Network cannot be empty");

        if (!IsValidEthereumAddress(AssetContract))
            return ValidationResult.Error("AssetContract must be a valid Ethereum address");

        if (string.IsNullOrWhiteSpace(Symbol))
            return ValidationResult.Error("Symbol cannot be empty");

        if (string.IsNullOrWhiteSpace(TokenName))
            return ValidationResult.Error("TokenName cannot be empty");

        if (TokenDecimals < 0 || TokenDecimals > 18)
            return ValidationResult.Error("TokenDecimals must be between 0 and 18");

        if (!IsValidEthereumAddress(Recipient))
            return ValidationResult.Error("Recipient must be a valid Ethereum address");

        if (Balance < 0)
            return ValidationResult.Error("Balance cannot be negative");

        return ValidationResult.Success;
    }

    private static bool IsValidEthereumAddress(string address) =>
        !string.IsNullOrWhiteSpace(address) &&
        address.StartsWith("0x") &&
        address.Length == 42 &&
        address[2..].All(c => char.IsAsciiHexDigit(c));
}
