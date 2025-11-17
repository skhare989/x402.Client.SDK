using System.Text.Json;
using FluentAssertions;
using X402.Client.SDK.Models;

namespace X402.Client.SDK.Tests.Models;

/// <summary>
/// Tests for SignedPayment validation and serialization.
/// </summary>
public class SignedPaymentTests
{
    private const string ValidAddress = "0x742d35Cc6634C0532925a3b844Bc9e7595f0bEb7";
    private const string ValidNonce = "0x1a2b3c4d5e6f7890abcdef1234567890abcdef1234567890abcdef1234567890";
    private const byte ValidV = 27;
    private const string ValidR = "0x1a2b3c4d5e6f7890abcdef1234567890abcdef1234567890abcdef1234567890";
    private const string ValidS = "0x9876543210fedcba9876543210fedcba9876543210fedcba9876543210fedcba";

    private static Eip3009Payload CreateValidPayload() => new()
    {
        From = ValidAddress,
        To = ValidAddress,
        Value = "100",
        ValidAfter = 0,
        ValidBefore = DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds(),
        Nonce = ValidNonce,
        V = ValidV,
        R = ValidR,
        S = ValidS
    };

    [Fact]
    public void Validate_WithValidData_ShouldSucceed()
    {
        // Arrange
        var payment = new SignedPayment
        {
            X402Version = 1,
            Scheme = "eip3009",
            Network = "base-sepolia",
            Payload = CreateValidPayload()
        };

        // Act
        var result = payment.Validate();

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
        var payment = new SignedPayment
        {
            X402Version = version,
            Scheme = "eip3009",
            Network = "base-sepolia",
            Payload = CreateValidPayload()
        };

        // Act
        var result = payment.Validate();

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
        var payment = new SignedPayment
        {
            X402Version = 1,
            Scheme = emptyScheme,
            Network = "base-sepolia",
            Payload = CreateValidPayload()
        };

        // Act
        var result = payment.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Scheme cannot be empty");
    }

    [Theory]
    [InlineData("eip712")]
    [InlineData("bitcoin")]
    [InlineData("solana")]
    public void Validate_WithUnsupportedScheme_ShouldFail(string unsupportedScheme)
    {
        // Arrange
        var payment = new SignedPayment
        {
            X402Version = 1,
            Scheme = unsupportedScheme,
            Network = "base-sepolia",
            Payload = CreateValidPayload()
        };

        // Act
        var result = payment.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Only 'eip3009' scheme is currently supported");
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Validate_WithEmptyNetwork_ShouldFail(string emptyNetwork)
    {
        // Arrange
        var payment = new SignedPayment
        {
            X402Version = 1,
            Scheme = "eip3009",
            Network = emptyNetwork,
            Payload = CreateValidPayload()
        };

        // Act
        var result = payment.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Network cannot be empty");
    }

    [Fact]
    public void Validate_WithInvalidPayload_ShouldFail()
    {
        // Arrange
        var invalidPayload = CreateValidPayload() with { From = "invalid-address" };

        var payment = new SignedPayment
        {
            X402Version = 1,
            Scheme = "eip3009",
            Network = "base-sepolia",
            Payload = invalidPayload
        };

        // Act
        var result = payment.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("From must be a valid Ethereum address");
    }

    [Fact]
    public void Serialize_ShouldProduceCamelCaseJson()
    {
        // Arrange
        var payment = new SignedPayment
        {
            X402Version = 1,
            Scheme = "eip3009",
            Network = "base-sepolia",
            Payload = CreateValidPayload()
        };

        // Act
        var json = JsonSerializer.Serialize(payment, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        // Assert
        json.Should().Contain("\"x402Version\"");
        json.Should().Contain("\"scheme\"");
        json.Should().Contain("\"network\"");
        json.Should().Contain("\"payload\"");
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
            "payload": {
                "from": "{{ValidAddress}}",
                "to": "{{ValidAddress}}",
                "value": "100",
                "validAfter": 0,
                "validBefore": 1731615600,
                "nonce": "{{ValidNonce}}",
                "v": 27,
                "r": "{{ValidR}}",
                "s": "{{ValidS}}"
            }
        }
        """;

        // Act
        var payment = JsonSerializer.Deserialize<SignedPayment>(json, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        // Assert
        payment.Should().NotBeNull();
        payment!.X402Version.Should().Be(1);
        payment.Scheme.Should().Be("eip3009");
        payment.Network.Should().Be("base-sepolia");
        payment.Payload.Should().NotBeNull();
        payment.Payload.From.Should().Be(ValidAddress);
    }

    [Fact]
    public void FromRequirementAndPayload_ShouldCreateCorrectly()
    {
        // Arrange
        var requirement = new PaymentRequirement
        {
            X402Version = 1,
            Scheme = "eip3009",
            Network = "base-sepolia",
            MaxAmountRequired = "0.0001",
            Resource = "/v1/joke",
            Description = "Get a joke",
            MimeType = "application/json",
            Recipient = ValidAddress,
            ValidBefore = DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds(),
            AssetContract = ValidAddress,
            Metadata = new TokenMetadata
            {
                TokenSymbol = "USDC",
                TokenName = "USD Coin",
                TokenDecimals = 6
            }
        };

        var payload = CreateValidPayload();

        // Act
        var payment = SignedPayment.FromRequirementAndPayload(requirement, payload);

        // Assert
        payment.X402Version.Should().Be(requirement.X402Version);
        payment.Scheme.Should().Be(requirement.Scheme);
        payment.Network.Should().Be(requirement.Network);
        payment.Payload.Should().Be(payload);
    }

    [Theory]
    [InlineData("ethereum-mainnet")]
    [InlineData("base-sepolia")]
    [InlineData("polygon-mainnet")]
    public void Validate_WithValidNetworks_ShouldSucceed(string network)
    {
        // Arrange
        var payment = new SignedPayment
        {
            X402Version = 1,
            Scheme = "eip3009",
            Network = network,
            Payload = CreateValidPayload()
        };

        // Act
        var result = payment.Validate();

        // Assert
        result.IsValid.Should().BeTrue();
    }
}
