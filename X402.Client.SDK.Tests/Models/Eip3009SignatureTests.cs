using System.Text.Json;
using FluentAssertions;
using X402.Client.SDK.Models;

namespace X402.Client.SDK.Tests.Models;

/// <summary>
/// Tests for Eip3009Signature validation and serialization.
/// </summary>
public class Eip3009SignatureTests
{
    private const byte ValidV = 27;
    private const string ValidR = "0x1a2b3c4d5e6f7890abcdef1234567890abcdef1234567890abcdef1234567890";
    private const string ValidS = "0x9876543210fedcba9876543210fedcba9876543210fedcba9876543210fedcba";

    [Fact]
    public void Validate_WithValidData_ShouldSucceed()
    {
        // Arrange
        var signature = new Eip3009Signature
        {
            V = ValidV,
            R = ValidR,
            S = ValidS
        };

        // Act
        var result = signature.Validate();

        // Assert
        result.IsValid.Should().BeTrue();
        result.ErrorMessage.Should().BeNull();
    }

    [Theory]
    [InlineData((byte)26)]
    [InlineData((byte)29)]
    [InlineData((byte)0)]
    [InlineData((byte)255)]
    public void Validate_WithInvalidV_ShouldFail(byte invalidV)
    {
        // Arrange
        var signature = new Eip3009Signature
        {
            V = invalidV,
            R = ValidR,
            S = ValidS
        };

        // Act
        var result = signature.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Signature V must be 27 or 28");
    }

    [Theory]
    [InlineData("")]
    [InlineData("0x123")]  // Too short
    [InlineData("1a2b3c4d5e6f7890abcdef1234567890abcdef1234567890abcdef1234567890")]  // Missing 0x
    [InlineData("0xZZZZ3c4d5e6f7890abcdef1234567890abcdef1234567890abcdef1234567890")]  // Invalid hex
    public void Validate_WithInvalidR_ShouldFail(string invalidR)
    {
        // Arrange
        var signature = new Eip3009Signature
        {
            V = ValidV,
            R = invalidR,
            S = ValidS
        };

        // Act
        var result = signature.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Signature R must be a 32-byte hex string");
    }

    [Theory]
    [InlineData("")]
    [InlineData("0x123")]  // Too short
    [InlineData("9876543210fedcba9876543210fedcba9876543210fedcba9876543210fedcba")]  // Missing 0x
    [InlineData("0xZZZZ543210fedcba9876543210fedcba9876543210fedcba9876543210fedcba")]  // Invalid hex
    public void Validate_WithInvalidS_ShouldFail(string invalidS)
    {
        // Arrange
        var signature = new Eip3009Signature
        {
            V = ValidV,
            R = ValidR,
            S = invalidS
        };

        // Act
        var result = signature.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Signature S must be a 32-byte hex string");
    }

    [Theory]
    [InlineData((byte)27)]
    [InlineData((byte)28)]
    public void Validate_WithValidV_ShouldSucceed(byte validV)
    {
        // Arrange
        var signature = new Eip3009Signature
        {
            V = validV,
            R = ValidR,
            S = ValidS
        };

        // Act
        var result = signature.Validate();

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Serialize_ShouldProduceCamelCaseJson()
    {
        // Arrange
        var signature = new Eip3009Signature
        {
            V = ValidV,
            R = ValidR,
            S = ValidS
        };

        // Act
        var json = JsonSerializer.Serialize(signature, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        // Assert
        json.Should().Contain("\"v\"");
        json.Should().Contain("\"r\"");
        json.Should().Contain("\"s\"");
        json.Should().NotContain("\"V\"");
    }

    [Fact]
    public void Deserialize_ShouldParseCorrectly()
    {
        // Arrange
        var json = $$"""
        {
            "v": 27,
            "r": "{{ValidR}}",
            "s": "{{ValidS}}"
        }
        """;

        // Act
        var signature = JsonSerializer.Deserialize<Eip3009Signature>(json, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        // Assert
        signature.Should().NotBeNull();
        signature!.V.Should().Be(27);
        signature.R.Should().Be(ValidR);
        signature.S.Should().Be(ValidS);
    }

    [Fact]
    public void RecordEquality_WithSameValues_ShouldBeEqual()
    {
        // Arrange
        var sig1 = new Eip3009Signature { V = ValidV, R = ValidR, S = ValidS };
        var sig2 = new Eip3009Signature { V = ValidV, R = ValidR, S = ValidS };

        // Act & Assert
        sig1.Should().Be(sig2);
        (sig1 == sig2).Should().BeTrue();
    }

    [Fact]
    public void RecordEquality_WithDifferentValues_ShouldNotBeEqual()
    {
        // Arrange
        var sig1 = new Eip3009Signature { V = 27, R = ValidR, S = ValidS };
        var sig2 = new Eip3009Signature { V = 28, R = ValidR, S = ValidS };

        // Act & Assert
        sig1.Should().NotBe(sig2);
        (sig1 == sig2).Should().BeFalse();
    }
}
