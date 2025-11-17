using FluentAssertions;
using X402.Client.SDK.Models;
using X402.Client.SDK.Models.Extensions;

namespace X402.Client.SDK.Tests.Models.Extensions;

/// <summary>
/// Tests for PaymentRequirementExtensions methods.
/// </summary>
public class PaymentRequirementExtensionsTests
{
    private const string ValidAddress = "0x742d35Cc6634C0532925a3b844Bc9e7595f0bEb7";

    private static PaymentRequirement CreateRequirement(
        string amount = "0.0001",
        int decimals = 6,
        string symbol = "USDC",
        string network = "base-sepolia",
        long? validBefore = null) => new()
    {
        X402Version = 1,
        Scheme = "eip3009",
        Network = network,
        MaxAmountRequired = amount,
        Resource = "/v1/joke",
        Description = "Test payment",
        MimeType = "application/json",
        Recipient = ValidAddress,
        ValidBefore = validBefore ?? DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds(),
        AssetContract = ValidAddress,
        Metadata = new TokenMetadata
        {
            TokenSymbol = symbol,
            TokenName = $"{symbol} Token",
            TokenDecimals = decimals
        }
    };

    [Theory]
    [InlineData("0.0001", 6, "100")]
    [InlineData("1", 18, "1000000000000000000")]
    [InlineData("0.5", 6, "500000")]
    public void GetSmallestUnitAmount_ShouldConvertCorrectly(string amount, int decimals, string expected)
    {
        // Arrange
        var requirement = CreateRequirement(amount, decimals);

        // Act
        var result = requirement.GetSmallestUnitAmount();

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("0.0001", "USDC", "0.0001 USDC")]
    [InlineData("1.5", "ETH", "1.5 ETH")]
    [InlineData("100", "DAI", "100 DAI")]
    public void GetFormattedAmount_ShouldFormatCorrectly(string amount, string symbol, string expected)
    {
        // Arrange
        var requirement = CreateRequirement(amount, 18, symbol);

        // Act
        var result = requirement.GetFormattedAmount();

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void IsExpired_WithFutureTimestamp_ShouldReturnFalse()
    {
        // Arrange
        var requirement = CreateRequirement(validBefore: DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds());

        // Act
        var result = requirement.IsExpired();

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsExpired_WithPastTimestamp_ShouldReturnTrue()
    {
        // Arrange
        var requirement = CreateRequirement(validBefore: DateTimeOffset.UtcNow.AddHours(-1).ToUnixTimeSeconds());

        // Act
        var result = requirement.IsExpired();

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void TimeUntilExpiry_WithFutureTimestamp_ShouldReturnPositiveTimeSpan()
    {
        // Arrange
        var requirement = CreateRequirement(validBefore: DateTimeOffset.UtcNow.AddHours(2).ToUnixTimeSeconds());

        // Act
        var result = requirement.TimeUntilExpiry();

        // Assert
        result.Should().BeGreaterThan(TimeSpan.Zero);
        result.Should().BeLessThan(TimeSpan.FromHours(2.1));  // Allow some tolerance
    }

    [Fact]
    public void TimeUntilExpiry_WithPastTimestamp_ShouldReturnZero()
    {
        // Arrange
        var requirement = CreateRequirement(validBefore: DateTimeOffset.UtcNow.AddHours(-1).ToUnixTimeSeconds());

        // Act
        var result = requirement.TimeUntilExpiry();

        // Assert
        result.Should().Be(TimeSpan.Zero);
    }

    [Fact]
    public void GetExpiryTime_ShouldReturnCorrectDateTimeOffset()
    {
        // Arrange
        var expectedExpiry = DateTimeOffset.UtcNow.AddHours(1);
        var requirement = CreateRequirement(validBefore: expectedExpiry.ToUnixTimeSeconds());

        // Act
        var result = requirement.GetExpiryTime();

        // Assert
        result.Should().BeCloseTo(expectedExpiry, TimeSpan.FromSeconds(1));
    }

    [Theory]
    [InlineData("ethereum-mainnet", 1)]
    [InlineData("base-sepolia", 84532)]
    [InlineData("polygon-mainnet", 137)]
    public void GetChainId_WithValidNetwork_ShouldReturnChainId(string network, int expectedChainId)
    {
        // Arrange
        var requirement = CreateRequirement(network: network);

        // Act
        var result = requirement.GetChainId();

        // Assert
        result.Should().Be(expectedChainId);
    }

    [Fact]
    public void GetChainId_WithInvalidNetwork_ShouldReturnNull()
    {
        // Arrange
        var requirement = CreateRequirement(network: "unknown-network");

        // Act
        var result = requirement.GetChainId();

        // Assert
        result.Should().BeNull();
    }

    [Theory]
    [InlineData("ethereum-sepolia", true)]
    [InlineData("base-sepolia", true)]
    [InlineData("ethereum-mainnet", false)]
    [InlineData("base-mainnet", false)]
    public void IsTestnet_ShouldIdentifyCorrectly(string network, bool expected)
    {
        // Arrange
        var requirement = CreateRequirement(network: network);

        // Act
        var result = requirement.IsTestnet();

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("ethereum-mainnet", true)]
    [InlineData("base-mainnet", true)]
    [InlineData("ethereum-sepolia", false)]
    [InlineData("base-sepolia", false)]
    public void IsMainnet_ShouldIdentifyCorrectly(string network, bool expected)
    {
        // Arrange
        var requirement = CreateRequirement(network: network);

        // Act
        var result = requirement.IsMainnet();

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("ethereum-mainnet", "ETH")]
    [InlineData("base-sepolia", "ETH")]
    [InlineData("polygon-mainnet", "MATIC")]
    public void GetNativeCurrency_WithValidNetwork_ShouldReturnCurrency(string network, string expectedCurrency)
    {
        // Arrange
        var requirement = CreateRequirement(network: network);

        // Act
        var result = requirement.GetNativeCurrency();

        // Assert
        result.Should().Be(expectedCurrency);
    }

    [Fact]
    public void GetNativeCurrency_WithUnknownNetwork_ShouldReturnNull()
    {
        // Arrange
        var requirement = CreateRequirement(network: "unknown-network");

        // Act
        var result = requirement.GetNativeCurrency();

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public void ToTokenOption_ShouldCreateCorrectly()
    {
        // Arrange
        var requirement = CreateRequirement();
        var userBalance = 100.50m;

        // Act
        var result = requirement.ToTokenOption(userBalance);

        // Assert
        result.Network.Should().Be(requirement.Network);
        result.AssetContract.Should().Be(requirement.AssetContract);
        result.Symbol.Should().Be(requirement.Metadata.TokenSymbol);
        result.TokenName.Should().Be(requirement.Metadata.TokenName);
        result.TokenDecimals.Should().Be(requirement.Metadata.TokenDecimals);
        result.Recipient.Should().Be(requirement.Recipient);
        result.Balance.Should().Be(userBalance);
    }

    [Fact]
    public void ToTokenOption_WithDefaultBalance_ShouldUseZero()
    {
        // Arrange
        var requirement = CreateRequirement();

        // Act
        var result = requirement.ToTokenOption();

        // Assert
        result.Balance.Should().Be(0);
    }

    [Theory]
    [InlineData("0.0001", 1.0, true)]
    [InlineData("0.0001", 0.0001, true)]
    [InlineData("0.0001", 0.00009, false)]
    [InlineData("100", 99.99, false)]
    public void HasSufficientBalance_ShouldCheckCorrectly(string required, decimal userBalance, bool expected)
    {
        // Arrange
        var requirement = CreateRequirement(amount: required);

        // Act
        var result = requirement.HasSufficientBalance(userBalance);

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void GetDisplayDescription_ShouldFormatCorrectly()
    {
        // Arrange
        var requirement = CreateRequirement(amount: "0.0001", symbol: "USDC");
        requirement = requirement with { Description = "API Access Fee" };

        // Act
        var result = requirement.GetDisplayDescription();

        // Assert
        result.Should().Be("Pay 0.0001 USDC for API Access Fee");
    }

    [Theory]
    [InlineData("eip3009", true)]
    [InlineData("eip-3009", false)]  // Not supported format
    [InlineData("bitcoin", false)]
    public void IsSupportedScheme_ShouldValidateCorrectly(string scheme, bool expected)
    {
        // Arrange
        var requirement = CreateRequirement();
        requirement = requirement with { Scheme = scheme };

        // Act
        var result = requirement.IsSupportedScheme();

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("ethereum-mainnet", "Mainnet")]
    [InlineData("base-sepolia", "Testnet")]
    [InlineData("unknown-network", "Unknown")]
    public void GetNetworkType_ShouldReturnCorrectType(string network, string expected)
    {
        // Arrange
        var requirement = CreateRequirement(network: network);

        // Act
        var result = requirement.GetNetworkType();

        // Assert
        result.Should().Be(expected);
    }
}
