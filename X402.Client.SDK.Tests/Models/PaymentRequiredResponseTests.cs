using System.Text.Json;
using FluentAssertions;
using X402.Client.SDK.Models;

namespace X402.Client.SDK.Tests.Models;

/// <summary>
/// Tests for PaymentRequiredResponse (HTTP 402 response body) validation and serialization.
/// </summary>
public class PaymentRequiredResponseTests
{
    private const string ValidAddress = "0x742d35Cc6634C0532925a3b844Bc9e7595f0bEb7";

    private static PaymentRequirement CreateValidRequirement() => new()
    {
        X402Version = 1,
        Scheme = "eip3009",
        Network = "base-sepolia",
        MaxAmountRequired = "0.0001",
        Resource = "/v1/joke",
        Description = "Test payment",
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

    [Fact]
    public void Validate_WithValidSingleRequirement_ShouldSucceed()
    {
        // Arrange
        var response = new PaymentRequiredResponse
        {
            Error = "payment required",
            PaymentRequirements = new List<PaymentRequirement> { CreateValidRequirement() }
        };

        // Act
        var result = response.Validate();

        // Assert
        result.IsValid.Should().BeTrue();
        result.ErrorMessage.Should().BeNull();
    }

    [Fact]
    public void Validate_WithMultipleRequirements_ShouldSucceed()
    {
        // Arrange
        var requirement1 = CreateValidRequirement();
        var requirement2 = CreateValidRequirement() with { Network = "ethereum-mainnet" };

        var response = new PaymentRequiredResponse
        {
            Error = "payment required",
            PaymentRequirements = new List<PaymentRequirement> { requirement1, requirement2 }
        };

        // Act
        var result = response.Validate();

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Validate_WithEmptyError_ShouldFail(string emptyError)
    {
        // Arrange
        var response = new PaymentRequiredResponse
        {
            Error = emptyError,
            PaymentRequirements = new List<PaymentRequirement> { CreateValidRequirement() }
        };

        // Act
        var result = response.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Error message cannot be empty");
    }

    [Fact]
    public void Validate_WithEmptyPaymentRequirements_ShouldFail()
    {
        // Arrange
        var response = new PaymentRequiredResponse
        {
            Error = "payment required",
            PaymentRequirements = new List<PaymentRequirement>()
        };

        // Act
        var result = response.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("PaymentRequirements cannot be empty");
    }

    [Fact]
    public void Validate_WithInvalidRequirement_ShouldFail()
    {
        // Arrange
        var invalidRequirement = CreateValidRequirement() with { MaxAmountRequired = "0" };  // Invalid

        var response = new PaymentRequiredResponse
        {
            Error = "payment required",
            PaymentRequirements = new List<PaymentRequirement> { invalidRequirement }
        };

        // Act
        var result = response.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("MaxAmountRequired must be a valid positive decimal number");
    }

    [Fact]
    public void Serialize_ShouldProduceCamelCaseJson()
    {
        // Arrange
        var response = new PaymentRequiredResponse
        {
            Error = "payment required",
            PaymentRequirements = new List<PaymentRequirement> { CreateValidRequirement() }
        };

        // Act
        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        // Assert
        json.Should().Contain("\"error\"");
        json.Should().Contain("\"paymentRequirements\"");
        json.Should().NotContain("\"Error\"");
    }

    [Fact]
    public void Deserialize_ShouldParseCorrectly()
    {
        // Arrange
        var json = $$"""
        {
            "error": "payment required",
            "paymentRequirements": [
                {
                    "x402Version": 1,
                    "scheme": "eip3009",
                    "network": "base-sepolia",
                    "maxAmountRequired": "0.0001",
                    "resource": "/v1/joke",
                    "description": "API Access Fee",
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
            ]
        }
        """;

        // Act
        var response = JsonSerializer.Deserialize<PaymentRequiredResponse>(json, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        // Assert
        response.Should().NotBeNull();
        response!.Error.Should().Be("payment required");
        response.PaymentRequirements.Should().HaveCount(1);
        response.PaymentRequirements[0].Network.Should().Be("base-sepolia");
    }

    [Fact]
    public void Deserialize_WithMultiplePaymentOptions_ShouldParseCorrectly()
    {
        // Arrange
        var json = $$"""
        {
            "error": "payment required",
            "paymentRequirements": [
                {
                    "x402Version": 1,
                    "scheme": "eip3009",
                    "network": "base-sepolia",
                    "maxAmountRequired": "0.0001",
                    "resource": "/v1/joke",
                    "description": "Pay with USDC on Base",
                    "mimeType": "application/json",
                    "recipient": "{{ValidAddress}}",
                    "validBefore": 1731615600,
                    "assetContract": "{{ValidAddress}}",
                    "metadata": {
                        "tokenSymbol": "USDC",
                        "tokenName": "USD Coin",
                        "tokenDecimals": 6
                    }
                },
                {
                    "x402Version": 1,
                    "scheme": "eip3009",
                    "network": "ethereum-mainnet",
                    "maxAmountRequired": "0.0001",
                    "resource": "/v1/joke",
                    "description": "Pay with DAI on Ethereum",
                    "mimeType": "application/json",
                    "recipient": "{{ValidAddress}}",
                    "validBefore": 1731615600,
                    "assetContract": "{{ValidAddress}}",
                    "metadata": {
                        "tokenSymbol": "DAI",
                        "tokenName": "Dai Stablecoin",
                        "tokenDecimals": 18
                    }
                }
            ]
        }
        """;

        // Act
        var response = JsonSerializer.Deserialize<PaymentRequiredResponse>(json, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        // Assert
        response.Should().NotBeNull();
        response!.PaymentRequirements.Should().HaveCount(2);
        response.PaymentRequirements[0].Metadata.TokenSymbol.Should().Be("USDC");
        response.PaymentRequirements[1].Metadata.TokenSymbol.Should().Be("DAI");
    }
}
