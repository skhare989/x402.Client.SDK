using FluentAssertions;
using X402.Client.SDK.Models.Constants;
using X402.Client.SDK.Models.Enums;

namespace X402.Client.SDK.Tests.Models.Constants;

/// <summary>
/// Tests for NetworkConstants mappings and lookups.
/// </summary>
public class NetworkConstantsTests
{
    [Theory]
    [InlineData("ethereum-mainnet", 1)]
    [InlineData("ethereum-sepolia", 11155111)]
    [InlineData("base-mainnet", 8453)]
    [InlineData("base-sepolia", 84532)]
    [InlineData("polygon-mainnet", 137)]
    [InlineData("arbitrum-mainnet", 42161)]
    [InlineData("optimism-mainnet", 10)]
    public void ChainIds_ShouldHaveCorrectMappings(string network, int expectedChainId)
    {
        // Act
        var chainId = NetworkConstants.ChainIds[network];

        // Assert
        chainId.Should().Be(expectedChainId);
    }

    [Theory]
    [InlineData(1, "ethereum-mainnet")]
    [InlineData(11155111, "ethereum-sepolia")]
    [InlineData(8453, "base-mainnet")]
    [InlineData(84532, "base-sepolia")]
    public void NetworksByChainId_ShouldHaveCorrectReverseMappings(int chainId, string expectedNetwork)
    {
        // Act
        var network = NetworkConstants.NetworksByChainId[chainId];

        // Assert
        network.Should().Be(expectedNetwork);
    }

    [Theory]
    [InlineData("ethereum-mainnet", "ETH")]
    [InlineData("base-sepolia", "ETH")]
    [InlineData("polygon-mainnet", "MATIC")]
    [InlineData("optimism-mainnet", "ETH")]
    public void NativeCurrencies_ShouldHaveCorrectMappings(string network, string expectedCurrency)
    {
        // Act
        var currency = NetworkConstants.NativeCurrencies[network];

        // Assert
        currency.Should().Be(expectedCurrency);
    }

    [Theory]
    [InlineData("ethereum-sepolia")]
    [InlineData("base-sepolia")]
    [InlineData("polygon-amoy")]
    [InlineData("arbitrum-sepolia")]
    [InlineData("optimism-sepolia")]
    public void TestnetNetworks_ShouldContainAllTestnets(string testnet)
    {
        // Assert
        NetworkConstants.TestnetNetworks.Should().Contain(testnet);
    }

    [Theory]
    [InlineData("ethereum-mainnet")]
    [InlineData("base-mainnet")]
    [InlineData("polygon-mainnet")]
    [InlineData("arbitrum-mainnet")]
    [InlineData("optimism-mainnet")]
    public void MainnetNetworks_ShouldContainAllMainnets(string mainnet)
    {
        // Assert
        NetworkConstants.MainnetNetworks.Should().Contain(mainnet);
    }

    [Theory]
    [InlineData("ethereum-mainnet", 1)]
    [InlineData("base-sepolia", 84532)]
    [InlineData("polygon-mainnet", 137)]
    public void GetChainId_WithValidNetwork_ShouldReturnChainId(string network, int expectedChainId)
    {
        // Act
        var result = NetworkConstants.GetChainId(network);

        // Assert
        result.Should().Be(expectedChainId);
    }

    [Fact]
    public void GetChainId_WithInvalidNetwork_ShouldReturnNull()
    {
        // Act
        var result = NetworkConstants.GetChainId("invalid-network");

        // Assert
        result.Should().BeNull();
    }

    [Theory]
    [InlineData(1, "ethereum-mainnet")]
    [InlineData(84532, "base-sepolia")]
    [InlineData(137, "polygon-mainnet")]
    public void GetNetwork_WithValidChainId_ShouldReturnNetwork(int chainId, string expectedNetwork)
    {
        // Act
        var result = NetworkConstants.GetNetwork(chainId);

        // Assert
        result.Should().Be(expectedNetwork);
    }

    [Fact]
    public void GetNetwork_WithInvalidChainId_ShouldReturnNull()
    {
        // Act
        var result = NetworkConstants.GetNetwork(999999);

        // Assert
        result.Should().BeNull();
    }

    [Theory]
    [InlineData("ethereum-sepolia", true)]
    [InlineData("base-sepolia", true)]
    [InlineData("polygon-mainnet", false)]
    [InlineData("base-mainnet", false)]
    public void IsTestnet_ShouldIdentifyCorrectly(string network, bool expected)
    {
        // Act
        var result = NetworkConstants.IsTestnet(network);

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("ethereum-mainnet", true)]
    [InlineData("base-mainnet", true)]
    [InlineData("polygon-sepolia", false)]
    [InlineData("base-sepolia", false)]
    public void IsMainnet_ShouldIdentifyCorrectly(string network, bool expected)
    {
        // Act
        var result = NetworkConstants.IsMainnet(network);

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void ChainIds_Count_ShouldMatchExpectedNetworks()
    {
        // Assert - Should have all 10 supported networks
        NetworkConstants.ChainIds.Should().HaveCount(10);
        NetworkConstants.NetworksByChainId.Should().HaveCount(10);
    }

    [Fact]
    public void NetworkIdentifiers_ShouldMapEnumsCorrectly()
    {
        // Assert
        NetworkConstants.NetworkIdentifiers[SupportedNetwork.BaseSepolia].Should().Be("base-sepolia");
        NetworkConstants.NetworkIdentifiers[SupportedNetwork.EthereumMainnet].Should().Be("ethereum-mainnet");
        NetworkConstants.NetworkIdentifiers[SupportedNetwork.PolygonMainnet].Should().Be("polygon-mainnet");
    }

    [Fact]
    public void ChainTypes_AllNetworksShouldBeEvm()
    {
        // Assert
        foreach (var (network, chainType) in NetworkConstants.ChainTypes)
        {
            chainType.Should().Be(ChainType.Evm,
                $"because all current networks are EVM-compatible, but {network} was {chainType}");
        }
    }
}
