namespace X402.Client.SDK.Models.Enums;

/// <summary>
/// Type of blockchain technology.
/// Determines the signing mechanism and transaction format.
/// </summary>
public enum ChainType
{
    /// <summary>
    /// Ethereum Virtual Machine (EVM) compatible chains.
    /// Includes Ethereum, Base, Polygon, Arbitrum, Optimism, and other EVM-compatible networks.
    /// Uses EIP-712 for typed data signing.
    /// </summary>
    Evm,

    /// <summary>
    /// Solana blockchain.
    /// Future support for Solana-based payments (not yet implemented in MVP).
    /// </summary>
    Solana
}
