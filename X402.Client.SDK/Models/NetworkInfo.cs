using System.Text.Json.Serialization;

namespace X402.Client.SDK.Models;

/// <summary>
/// Information about a supported blockchain network.
/// Maps to the Go struct: NetworkInfo
/// </summary>
public record NetworkInfo
{
    /// <summary>
    /// Network identifier (e.g., "base-sepolia", "ethereum-mainnet").
    /// Follows the format: {chain}-{network} in kebab-case.
    /// </summary>
    [JsonPropertyName("network")]
    public required string Network { get; init; }

    /// <summary>
    /// Numeric chain ID (e.g., "84532" for Base Sepolia, "1" for Ethereum Mainnet).
    /// Used in EIP-712 domain separator for signature verification.
    /// </summary>
    [JsonPropertyName("chainId")]
    public required string ChainId { get; init; }

    /// <summary>
    /// Chain type (e.g., "evm", "solana").
    /// Determines the signing mechanism and transaction format.
    /// </summary>
    [JsonPropertyName("chainType")]
    public required string ChainType { get; init; }

    /// <summary>
    /// Native currency symbol (e.g., "ETH", "MATIC", "SOL").
    /// The gas token for this network.
    /// </summary>
    [JsonPropertyName("nativeCurrency")]
    public required string NativeCurrency { get; init; }

    /// <summary>
    /// Validates the network information.
    /// </summary>
    /// <returns>ValidationResult indicating whether the network info is valid.</returns>
    public ValidationResult Validate()
    {
        if (string.IsNullOrWhiteSpace(Network))
            return ValidationResult.Error("Network identifier cannot be empty");

        if (string.IsNullOrWhiteSpace(ChainId) || !int.TryParse(ChainId, out var chainIdValue) || chainIdValue <= 0)
            return ValidationResult.Error("ChainId must be a positive integer");

        if (string.IsNullOrWhiteSpace(ChainType))
            return ValidationResult.Error("ChainType cannot be empty");

        if (string.IsNullOrWhiteSpace(NativeCurrency))
            return ValidationResult.Error("NativeCurrency cannot be empty");

        return ValidationResult.Success;
    }
}
