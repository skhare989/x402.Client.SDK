using System.Text.Json;
using FluentAssertions;
using X402.Client.SDK.Models;

namespace X402.Client.SDK.Tests.Models;

/// <summary>
/// Tests for PaymentRequirement validation and serialization.
/// </summary>
public class PaymentRequirementTests
{
    private const string ValidAddress = "0x742d35Cc6634C0532925a3b844Bc9e7595f0bEb7";

    private static TokenMetadata CreateValidMetadata() => new()
    {
        TokenSymbol = "USDC",
        TokenName = "USD Coin",
        TokenDecimals = 6
    };

    private static PaymentRequirement CreateValidRequirement() => new()
    {
        X402Version = 1,
        Scheme = "eip3009",
        Network = "base-sepolia",
        MaxAmountRequired = "0.0001",
        Resource = "/v1/joke",
        Description = "Get a programming joke",
        MimeType = "application/json",
        Recipient = ValidAddress,
        ValidBefore = DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds(),
        AssetContract = ValidAddress,
        Metadata = CreateValidMetadata()
    };

    [Fact]
    public void Validate_WithValidData_ShouldSucceed()
    {
        // Arrange
        var requirement = CreateValidRequirement();

        // Act
        var result = requirement.Validate();

        // Assert
        result.IsValid.Should().BeTrue();
        result.ErrorMessage.Should().BeNull();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(-1)]
    public void Validate_WithInvalidX402Version_ShouldFail(int version)
    {
        // Arrange
        var requirement = CreateValidRequirement() with { X402Version = version };

        // Act
        var result = requirement.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Unsupported x402 version");
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Validate_WithEmptyScheme_ShouldFail(string emptyScheme)
    {
        // Arrange
        var requirement = CreateValidRequirement() with { Scheme = emptyScheme };

        // Act
        var result = requirement.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Scheme cannot be empty");
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Validate_WithEmptyNetwork_ShouldFail(string emptyNetwork)
    {
        // Arrange
        var requirement = CreateValidRequirement() with { Network = emptyNetwork };

        // Act
        var result = requirement.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Network cannot be empty");
    }

    [Theory]
    [InlineData("")]
    [InlineData("0x123")]  // Too short
    [InlineData("742d35Cc6634C0532925a3b844Bc9e7595f0bEb7")]  // Missing 0x
    public void Validate_WithInvalidAssetContract_ShouldFail(string invalidAddress)
    {
        // Arrange
        var requirement = CreateValidRequirement() with { AssetContract = invalidAddress };

        // Act
        var result = requirement.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("AssetContract must be a valid Ethereum address");
    }

    [Theory]
    [InlineData("")]
    [InlineData("0x123")]  // Too short
    [InlineData("invalid")]
    public void Validate_WithInvalidRecipient_ShouldFail(string invalidAddress)
    {
        // Arrange
        var requirement = CreateValidRequirement() with { Recipient = invalidAddress };

        // Act
        var result = requirement.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Recipient must be a valid Ethereum address");
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("")]
    [InlineData("abc")]
    public void Validate_WithInvalidMaxAmountRequired_ShouldFail(string invalidAmount)
    {
        // Arrange
        var requirement = CreateValidRequirement() with { MaxAmountRequired = invalidAmount };

        // Act
        var result = requirement.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("MaxAmountRequired must be a valid positive decimal number");
    }

    [Fact]
    public void Validate_WithExpiredTimestamp_ShouldFail()
    {
        // Arrange
        var requirement = CreateValidRequirement() with { ValidBefore = DateTimeOffset.UtcNow.AddHours(-1).ToUnixTimeSeconds() };

        // Act
        var result = requirement.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Payment requirement has expired");
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Validate_WithEmptyResource_ShouldFail(string emptyResource)
    {
        // Arrange
        var requirement = CreateValidRequirement() with { Resource = emptyResource };

        // Act
        var result = requirement.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Resource cannot be empty");
    }

    [Fact]
    public void Validate_WithInvalidMetadata_ShouldFail()
    {
        // Arrange
        var invalidMetadata = new TokenMetadata
        {
            TokenSymbol = "",  // Invalid
            TokenName = "USD Coin",
            TokenDecimals = 6
        };
        var requirement = CreateValidRequirement() with { Metadata = invalidMetadata };

        // Act
        var result = requirement.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Serialize_ShouldProduceCamelCaseJson()
    {
        // Arrange
        var requirement = CreateValidRequirement();

        // Act
        var json = JsonSerializer.Serialize(requirement, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        // Assert
        json.Should().Contain("\"x402Version\"");
        json.Should().Contain("\"scheme\"");
        json.Should().Contain("\"network\"");
        json.Should().Contain("\"maxAmountRequired\"");
        json.Should().Contain("\"resource\"");
        json.Should().Contain("\"description\"");
        json.Should().Contain("\"mimeType\"");
        json.Should().Contain("\"recipient\"");
        json.Should().Contain("\"validBefore\"");
        json.Should().Contain("\"assetContract\"");
        json.Should().Contain("\"metadata\"");
    }

    [Fact]
    public void Deserialize_ShouldParseCorrectly()
    {
        // Arrange
        var json = $$"""
        {
            "x402Version": 1,
            "scheme": "eip3009",
            "network": "base-sepolia",
            "maxAmountRequired": "0.0001",
            "resource": "/v1/joke",
            "description": "Get a programming joke",
            "mimeType": "application/json",
            "recipient": "{{ValidAddress}}",
            "validBefore": 1731615600,
            "assetContract": "{{ValidAddress}}",
            "metadata": {
                "tokenSymbol": "USDC",
                "tokenName": "USD Coin",
                "tokenDecimals": 6
            }
        }
        """;

        // Act
        var requirement = JsonSerializer.Deserialize<PaymentRequirement>(json, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        // Assert
        requirement.Should().NotBeNull();
        requirement!.X402Version.Should().Be(1);
        requirement.Scheme.Should().Be("eip3009");
        requirement.Network.Should().Be("base-sepolia");
        requirement.MaxAmountRequired.Should().Be("0.0001");
        requirement.Resource.Should().Be("/v1/joke");
        requirement.Metadata.TokenSymbol.Should().Be("USDC");
    }

    [Theory]
    [InlineData("ethereum-mainnet")]
    [InlineData("base-sepolia")]
    [InlineData("polygon-mainnet")]
    public void Validate_WithValidNetworks_ShouldSucceed(string network)
    {
        // Arrange
        var requirement = CreateValidRequirement() with { Network = network };

        // Act
        var result = requirement.Validate();

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("0.0001")]
    [InlineData("1")]
    [InlineData("100.50")]
    [InlineData("0.000001")]
    public void Validate_WithValidAmounts_ShouldSucceed(string amount)
    {
        // Arrange
        var requirement = CreateValidRequirement() with { MaxAmountRequired = amount };

        // Act
        var result = requirement.Validate();

        // Assert
        result.IsValid.Should().BeTrue();
    }
}
