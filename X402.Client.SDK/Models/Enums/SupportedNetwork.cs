namespace X402.Client.SDK.Models.Enums;

/// <summary>
/// Blockchain networks supported by the x402 protocol.
/// Each network has a corresponding chain ID and RPC endpoint.
/// </summary>
public enum SupportedNetwork
{
    /// <summary>
    /// Ethereum Mainnet (Chain ID: 1).
    /// The primary Ethereum network for production deployments.
    /// </summary>
    EthereumMainnet,

    /// <summary>
    /// Ethereum Sepolia Testnet (Chain ID: 11155111).
    /// Ethereum's primary testnet for development and testing.
    /// </summary>
    EthereumSepolia,

    /// <summary>
    /// Base Mainnet (Chain ID: 8453).
    /// Coinbase's L2 solution built on Optimism, offering low fees and fast transactions.
    /// </summary>
    BaseMainnet,

    /// <summary>
    /// Base Sepolia Testnet (Chain ID: 84532).
    /// Base's testnet for development and testing.
    /// </summary>
    BaseSepolia,

    /// <summary>
    /// Polygon Mainnet (Chain ID: 137).
    /// Polygon's PoS sidechain offering low-cost transactions.
    /// </summary>
    PolygonMainnet,

    /// <summary>
    /// Polygon Amoy Testnet (Chain ID: 80002).
    /// Polygon's testnet (replacement for Mumbai).
    /// </summary>
    PolygonAmoy,

    /// <summary>
    /// Arbitrum One Mainnet (Chain ID: 42161).
    /// Arbitrum's optimistic rollup L2 solution.
    /// </summary>
    ArbitrumMainnet,

    /// <summary>
    /// Arbitrum Sepolia Testnet (Chain ID: 421614).
    /// Arbitrum's testnet for development and testing.
    /// </summary>
    ArbitrumSepolia,

    /// <summary>
    /// Optimism Mainnet (Chain ID: 10).
    /// Optimism's optimistic rollup L2 solution.
    /// </summary>
    OptimismMainnet,

    /// <summary>
    /// Optimism Sepolia Testnet (Chain ID: 11155420).
    /// Optimism's testnet for development and testing.
    /// </summary>
    OptimismSepolia
}
