using System.Text.Json;
using FluentAssertions;
using X402.Client.SDK.Models;

namespace X402.Client.SDK.Tests.Models;

/// <summary>
/// Tests for Eip3009Transfer validation and serialization.
/// </summary>
public class Eip3009TransferTests
{
    private const string ValidAddress = "0x742d35Cc6634C0532925a3b844Bc9e7595f0bEb7";
    private const string ValidNonce = "0x1a2b3c4d5e6f7890abcdef1234567890abcdef1234567890abcdef1234567890";

    [Fact]
    public void Validate_WithValidData_ShouldSucceed()
    {
        // Arrange
        var transfer = new Eip3009Transfer
        {
            From = ValidAddress,
            To = ValidAddress,
            Value = "100",
            ValidAfter = 0,
            ValidBefore = DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds(),
            Nonce = ValidNonce
        };

        // Act
        var result = transfer.Validate();

        // Assert
        result.IsValid.Should().BeTrue();
        result.ErrorMessage.Should().BeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData("0x123")]  // Too short
    [InlineData("742d35Cc6634C0532925a3b844Bc9e7595f0bEb7")]  // Missing 0x
    [InlineData("0xZZZZ35Cc6634C0532925a3b844Bc9e7595f0bEb7")]  // Invalid hex
    public void Validate_WithInvalidFromAddress_ShouldFail(string invalidAddress)
    {
        // Arrange
        var transfer = new Eip3009Transfer
        {
            From = invalidAddress,
            To = ValidAddress,
            Value = "100",
            ValidAfter = 0,
            ValidBefore = DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds(),
            Nonce = ValidNonce
        };

        // Act
        var result = transfer.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("From must be a valid Ethereum address");
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("12.5")]  // Fractional not allowed
    public void Validate_WithInvalidValue_ShouldFail(string invalidValue)
    {
        // Arrange
        var transfer = new Eip3009Transfer
        {
            From = ValidAddress,
            To = ValidAddress,
            Value = invalidValue,
            ValidAfter = 0,
            ValidBefore = DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds(),
            Nonce = ValidNonce
        };

        // Act
        var result = transfer.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Value must be a positive integer string");
    }

    [Fact]
    public void Validate_WithExpiredTimestamp_ShouldFail()
    {
        // Arrange
        var transfer = new Eip3009Transfer
        {
            From = ValidAddress,
            To = ValidAddress,
            Value = "100",
            ValidAfter = 0,
            ValidBefore = DateTimeOffset.UtcNow.AddHours(-1).ToUnixTimeSeconds(), // Expired
            Nonce = ValidNonce
        };

        // Act
        var result = transfer.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Payment has expired");
    }

    [Fact]
    public void Validate_WithValidBeforeLessThanValidAfter_ShouldFail()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var transfer = new Eip3009Transfer
        {
            From = ValidAddress,
            To = ValidAddress,
            Value = "100",
            ValidAfter = now + 3600,  // Valid in 1 hour
            ValidBefore = now + 1800,  // Expires in 30 min (before validAfter!)
            Nonce = ValidNonce
        };

        // Act
        var result = transfer.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("ValidBefore must be greater than ValidAfter");
    }

    [Theory]
    [InlineData("")]
    [InlineData("0x123")]  // Too short
    [InlineData("1a2b3c4d5e6f7890abcdef1234567890abcdef1234567890abcdef1234567890")]  // Missing 0x
    [InlineData("0xZZZZ3c4d5e6f7890abcdef1234567890abcdef1234567890abcdef1234567890")]  // Invalid hex
    public void Validate_WithInvalidNonce_ShouldFail(string invalidNonce)
    {
        // Arrange
        var transfer = new Eip3009Transfer
        {
            From = ValidAddress,
            To = ValidAddress,
            Value = "100",
            ValidAfter = 0,
            ValidBefore = DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds(),
            Nonce = invalidNonce
        };

        // Act
        var result = transfer.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Nonce must be a 32-byte hex string");
    }

    [Fact]
    public void Serialize_ShouldProduceCamelCaseJson()
    {
        // Arrange
        var transfer = new Eip3009Transfer
        {
            From = ValidAddress,
            To = ValidAddress,
            Value = "100",
            ValidAfter = 0,
            ValidBefore = 1731615600,
            Nonce = ValidNonce
        };

        // Act
        var json = JsonSerializer.Serialize(transfer, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        // Assert
        json.Should().Contain("\"from\"");
        json.Should().Contain("\"to\"");
        json.Should().Contain("\"value\"");
        json.Should().Contain("\"validAfter\"");
        json.Should().Contain("\"validBefore\"");
        json.Should().Contain("\"nonce\"");
    }

    [Fact]
    public void Deserialize_ShouldParseCorrectly()
    {
        // Arrange
        var json = $$"""
        {
            "from": "{{ValidAddress}}",
            "to": "{{ValidAddress}}",
            "value": "100",
            "validAfter": 0,
            "validBefore": 1731615600,
            "nonce": "{{ValidNonce}}"
        }
        """;

        // Act
        var transfer = JsonSerializer.Deserialize<Eip3009Transfer>(json, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        // Assert
        transfer.Should().NotBeNull();
        transfer!.From.Should().Be(ValidAddress);
        transfer.To.Should().Be(ValidAddress);
        transfer.Value.Should().Be("100");
        transfer.ValidAfter.Should().Be(0);
        transfer.ValidBefore.Should().Be(1731615600);
        transfer.Nonce.Should().Be(ValidNonce);
    }

    [Theory]
    [InlineData("1")]
    [InlineData("100")]
    [InlineData("1000000000000000000")]  // 1 ETH in wei
    public void Validate_WithValidPositiveValues_ShouldSucceed(string value)
    {
        // Arrange
        var transfer = new Eip3009Transfer
        {
            From = ValidAddress,
            To = ValidAddress,
            Value = value,
            ValidAfter = 0,
            ValidBefore = DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds(),
            Nonce = ValidNonce
        };

        // Act
        var result = transfer.Validate();

        // Assert
        result.IsValid.Should().BeTrue();
    }
}
