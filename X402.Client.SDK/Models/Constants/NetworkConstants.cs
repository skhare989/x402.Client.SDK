using X402.Client.SDK.Models.Enums;

namespace X402.Client.SDK.Models.Constants;

/// <summary>
/// Constants for blockchain networks supported by the x402 protocol.
/// Provides mappings between network identifiers, chain IDs, and other network metadata.
/// </summary>
public static class NetworkConstants
{
    /// <summary>
    /// Maps network enum values to their string identifiers used in the protocol.
    /// Format: {chain}-{network} in kebab-case (e.g., "base-sepolia").
    /// </summary>
    public static readonly IReadOnlyDictionary<SupportedNetwork, string> NetworkIdentifiers = new Dictionary<SupportedNetwork, string>
    {
        [SupportedNetwork.EthereumMainnet] = "ethereum-mainnet",
        [SupportedNetwork.EthereumSepolia] = "ethereum-sepolia",
        [SupportedNetwork.BaseMainnet] = "base-mainnet",
        [SupportedNetwork.BaseSepolia] = "base-sepolia",
        [SupportedNetwork.PolygonMainnet] = "polygon-mainnet",
        [SupportedNetwork.PolygonAmoy] = "polygon-amoy",
        [SupportedNetwork.ArbitrumMainnet] = "arbitrum-mainnet",
        [SupportedNetwork.ArbitrumSepolia] = "arbitrum-sepolia",
        [SupportedNetwork.OptimismMainnet] = "optimism-mainnet",
        [SupportedNetwork.OptimismSepolia] = "optimism-sepolia"
    };

    /// <summary>
    /// Maps network identifiers to their numeric chain IDs.
    /// Used in EIP-712 domain separator for signature verification.
    /// </summary>
    public static readonly IReadOnlyDictionary<string, int> ChainIds = new Dictionary<string, int>
    {
        ["ethereum-mainnet"] = 1,
        ["ethereum-sepolia"] = 11155111,
        ["base-mainnet"] = 8453,
        ["base-sepolia"] = 84532,
        ["polygon-mainnet"] = 137,
        ["polygon-amoy"] = 80002,
        ["arbitrum-mainnet"] = 42161,
        ["arbitrum-sepolia"] = 421614,
        ["optimism-mainnet"] = 10,
        ["optimism-sepolia"] = 11155420
    };

    /// <summary>
    /// Maps chain IDs to their network identifiers.
    /// Reverse lookup for ChainIds dictionary.
    /// </summary>
    public static readonly IReadOnlyDictionary<int, string> NetworksByChainId = new Dictionary<int, string>
    {
        [1] = "ethereum-mainnet",
        [11155111] = "ethereum-sepolia",
        [8453] = "base-mainnet",
        [84532] = "base-sepolia",
        [137] = "polygon-mainnet",
        [80002] = "polygon-amoy",
        [42161] = "arbitrum-mainnet",
        [421614] = "arbitrum-sepolia",
        [10] = "optimism-mainnet",
        [11155420] = "optimism-sepolia"
    };

    /// <summary>
    /// Maps networks to their native currency symbols.
    /// Used for gas estimation and display purposes.
    /// </summary>
    public static readonly IReadOnlyDictionary<string, string> NativeCurrencies = new Dictionary<string, string>
    {
        ["ethereum-mainnet"] = "ETH",
        ["ethereum-sepolia"] = "ETH",
        ["base-mainnet"] = "ETH",
        ["base-sepolia"] = "ETH",
        ["polygon-mainnet"] = "MATIC",
        ["polygon-amoy"] = "MATIC",
        ["arbitrum-mainnet"] = "ETH",
        ["arbitrum-sepolia"] = "ETH",
        ["optimism-mainnet"] = "ETH",
        ["optimism-sepolia"] = "ETH"
    };

    /// <summary>
    /// Maps networks to their chain type.
    /// </summary>
    public static readonly IReadOnlyDictionary<string, ChainType> ChainTypes = new Dictionary<string, ChainType>
    {
        ["ethereum-mainnet"] = ChainType.Evm,
        ["ethereum-sepolia"] = ChainType.Evm,
        ["base-mainnet"] = ChainType.Evm,
        ["base-sepolia"] = ChainType.Evm,
        ["polygon-mainnet"] = ChainType.Evm,
        ["polygon-amoy"] = ChainType.Evm,
        ["arbitrum-mainnet"] = ChainType.Evm,
        ["arbitrum-sepolia"] = ChainType.Evm,
        ["optimism-mainnet"] = ChainType.Evm,
        ["optimism-sepolia"] = ChainType.Evm
    };

    /// <summary>
    /// Testnet identifiers for development and testing.
    /// </summary>
    public static readonly HashSet<string> TestnetNetworks =
    [
        "ethereum-sepolia",
        "base-sepolia",
        "polygon-amoy",
        "arbitrum-sepolia",
        "optimism-sepolia"
    ];

    /// <summary>
    /// Mainnet identifiers for production use.
    /// </summary>
    public static readonly HashSet<string> MainnetNetworks =
    [
        "ethereum-mainnet",
        "base-mainnet",
        "polygon-mainnet",
        "arbitrum-mainnet",
        "optimism-mainnet"
    ];

    /// <summary>
    /// Gets the chain ID for a given network identifier.
    /// </summary>
    /// <param name="network">The network identifier (e.g., "base-sepolia").</param>
    /// <returns>The chain ID, or null if the network is not supported.</returns>
    public static int? GetChainId(string network) =>
        ChainIds.TryGetValue(network, out var chainId) ? chainId : null;

    /// <summary>
    /// Gets the network identifier for a given chain ID.
    /// </summary>
    /// <param name="chainId">The chain ID.</param>
    /// <returns>The network identifier, or null if not found.</returns>
    public static string? GetNetwork(int chainId) =>
        NetworksByChainId.TryGetValue(chainId, out var network) ? network : null;

    /// <summary>
    /// Checks if a network is a testnet.
    /// </summary>
    /// <param name="network">The network identifier.</param>
    /// <returns>True if the network is a testnet, false otherwise.</returns>
    public static bool IsTestnet(string network) => TestnetNetworks.Contains(network);

    /// <summary>
    /// Checks if a network is a mainnet.
    /// </summary>
    /// <param name="network">The network identifier.</param>
    /// <returns>True if the network is a mainnet, false otherwise.</returns>
    public static bool IsMainnet(string network) => MainnetNetworks.Contains(network);
}
