using System.Text.Json;
using FluentAssertions;
using X402.Client.SDK.Models;

namespace X402.Client.SDK.Tests.Models;

/// <summary>
/// Tests for Eip3009Payload validation and serialization.
/// </summary>
public class Eip3009PayloadTests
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
        var payload = CreateValidPayload();

        // Act
        var result = payload.Validate();

        // Assert
        result.IsValid.Should().BeTrue();
        result.ErrorMessage.Should().BeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData("0x123")]  // Too short
    [InlineData("invalid")]
    public void Validate_WithInvalidFromAddress_ShouldFail(string invalidAddress)
    {
        // Arrange
        var payload = CreateValidPayload();
        payload = payload with { From = invalidAddress };

        // Act
        var result = payload.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("From must be a valid Ethereum address");
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("")]
    [InlineData("abc")]
    public void Validate_WithInvalidValue_ShouldFail(string invalidValue)
    {
        // Arrange
        var payload = CreateValidPayload();
        payload = payload with { Value = invalidValue };

        // Act
        var result = payload.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Value must be a positive integer string");
    }

    [Fact]
    public void Validate_WithExpiredTimestamp_ShouldFail()
    {
        // Arrange
        var payload = CreateValidPayload();
        payload = payload with { ValidBefore = DateTimeOffset.UtcNow.AddHours(-1).ToUnixTimeSeconds() };

        // Act
        var result = payload.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Payment has expired");
    }

    [Theory]
    [InlineData((byte)26)]
    [InlineData((byte)29)]
    public void Validate_WithInvalidV_ShouldFail(byte invalidV)
    {
        // Arrange
        var payload = CreateValidPayload();
        payload = payload with { V = invalidV };

        // Act
        var result = payload.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Signature V must be 27 or 28");
    }

    [Theory]
    [InlineData("")]
    [InlineData("0x123")]
    [InlineData("invalid")]
    public void Validate_WithInvalidR_ShouldFail(string invalidR)
    {
        // Arrange
        var payload = CreateValidPayload();
        payload = payload with { R = invalidR };

        // Act
        var result = payload.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Signature R must be a 32-byte hex string");
    }

    [Fact]
    public void Serialize_ShouldProduceCamelCaseJson()
    {
        // Arrange
        var payload = CreateValidPayload();

        // Act
        var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        // Assert
        json.Should().Contain("\"from\"");
        json.Should().Contain("\"to\"");
        json.Should().Contain("\"value\"");
        json.Should().Contain("\"validAfter\"");
        json.Should().Contain("\"validBefore\"");
        json.Should().Contain("\"nonce\"");
        json.Should().Contain("\"v\"");
        json.Should().Contain("\"r\"");
        json.Should().Contain("\"s\"");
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
            "nonce": "{{ValidNonce}}",
            "v": 27,
            "r": "{{ValidR}}",
            "s": "{{ValidS}}"
        }
        """;

        // Act
        var payload = JsonSerializer.Deserialize<Eip3009Payload>(json, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        // Assert
        payload.Should().NotBeNull();
        payload!.From.Should().Be(ValidAddress);
        payload.To.Should().Be(ValidAddress);
        payload.Value.Should().Be("100");
        payload.V.Should().Be(27);
        payload.R.Should().Be(ValidR);
        payload.S.Should().Be(ValidS);
    }

    [Fact]
    public void FromTransferAndSignature_ShouldCombineCorrectly()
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

        var signature = new Eip3009Signature
        {
            V = ValidV,
            R = ValidR,
            S = ValidS
        };

        // Act
        var payload = Eip3009Payload.FromTransferAndSignature(transfer, signature);

        // Assert
        payload.From.Should().Be(transfer.From);
        payload.To.Should().Be(transfer.To);
        payload.Value.Should().Be(transfer.Value);
        payload.ValidAfter.Should().Be(transfer.ValidAfter);
        payload.ValidBefore.Should().Be(transfer.ValidBefore);
        payload.Nonce.Should().Be(transfer.Nonce);
        payload.V.Should().Be(signature.V);
        payload.R.Should().Be(signature.R);
        payload.S.Should().Be(signature.S);
    }

    [Fact]
    public void RecordEquality_WithSameValues_ShouldBeEqual()
    {
        // Arrange
        var payload1 = CreateValidPayload();
        var payload2 = CreateValidPayload();

        // Act & Assert
        payload1.Should().Be(payload2);
    }
}
