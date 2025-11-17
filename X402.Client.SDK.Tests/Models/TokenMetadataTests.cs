using System.Text.Json;
using FluentAssertions;
using X402.Client.SDK.Models;

namespace X402.Client.SDK.Tests.Models;

/// <summary>
/// Tests for TokenMetadata model validation and serialization.
/// </summary>
public class TokenMetadataTests
{
    [Fact]
    public void Validate_WithValidData_ShouldSucceed()
    {
        // Arrange
        var metadata = new TokenMetadata
        {
            TokenSymbol = "USDC",
            TokenName = "USD Coin",
            TokenDecimals = 6
        };

        // Act
        var result = metadata.Validate();

        // Assert
        result.IsValid.Should().BeTrue();
        result.ErrorMessage.Should().BeNull();
    }

    [Theory]
    [InlineData("", "USD Coin", 6, "Token symbol cannot be empty")]
    [InlineData("  ", "USD Coin", 6, "Token symbol cannot be empty")]
    [InlineData("USDC", "", 6, "Token name cannot be empty")]
    [InlineData("USDC", "  ", 6, "Token name cannot be empty")]
    public void Validate_WithEmptyFields_ShouldFail(string symbol, string name, int decimals, string expectedError)
    {
        // Arrange
        var metadata = new TokenMetadata
        {
            TokenSymbol = symbol,
            TokenName = name,
            TokenDecimals = decimals
        };

        // Act
        var result = metadata.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Be(expectedError);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(19)]
    [InlineData(100)]
    public void Validate_WithInvalidDecimals_ShouldFail(int decimals)
    {
        // Arrange
        var metadata = new TokenMetadata
        {
            TokenSymbol = "USDC",
            TokenName = "USD Coin",
            TokenDecimals = decimals
        };

        // Act
        var result = metadata.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Be("Token decimals must be between 0 and 18");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    [InlineData(18)]
    public void Validate_WithValidDecimals_ShouldSucceed(int decimals)
    {
        // Arrange
        var metadata = new TokenMetadata
        {
            TokenSymbol = "TOKEN",
            TokenName = "Test Token",
            TokenDecimals = decimals
        };

        // Act
        var result = metadata.Validate();

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Serialize_ShouldProduceCamelCaseJson()
    {
        // Arrange
        var metadata = new TokenMetadata
        {
            TokenSymbol = "USDC",
            TokenName = "USD Coin",
            TokenDecimals = 6
        };

        // Act
        var json = JsonSerializer.Serialize(metadata, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        // Assert
        json.Should().Contain("\"tokenSymbol\"");
        json.Should().Contain("\"tokenName\"");
        json.Should().Contain("\"tokenDecimals\"");
        json.Should().NotContain("TokenSymbol");
    }

    [Fact]
    public void Deserialize_ShouldParseCorrectly()
    {
        // Arrange
        var json = """
        {
            "tokenSymbol": "DAI",
            "tokenName": "Dai Stablecoin",
            "tokenDecimals": 18
        }
        """;

        // Act
        var metadata = JsonSerializer.Deserialize<TokenMetadata>(json, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        // Assert
        metadata.Should().NotBeNull();
        metadata!.TokenSymbol.Should().Be("DAI");
        metadata.TokenName.Should().Be("Dai Stablecoin");
        metadata.TokenDecimals.Should().Be(18);
    }

    [Fact]
    public void RecordEquality_WithSameValues_ShouldBeEqual()
    {
        // Arrange
        var metadata1 = new TokenMetadata
        {
            TokenSymbol = "USDC",
            TokenName = "USD Coin",
            TokenDecimals = 6
        };

        var metadata2 = new TokenMetadata
        {
            TokenSymbol = "USDC",
            TokenName = "USD Coin",
            TokenDecimals = 6
        };

        // Act & Assert
        metadata1.Should().Be(metadata2);
        (metadata1 == metadata2).Should().BeTrue();
    }

    [Fact]
    public void RecordEquality_WithDifferentValues_ShouldNotBeEqual()
    {
        // Arrange
        var metadata1 = new TokenMetadata
        {
            TokenSymbol = "USDC",
            TokenName = "USD Coin",
            TokenDecimals = 6
        };

        var metadata2 = new TokenMetadata
        {
            TokenSymbol = "DAI",
            TokenName = "Dai Stablecoin",
            TokenDecimals = 18
        };

        // Act & Assert
        metadata1.Should().NotBe(metadata2);
        (metadata1 == metadata2).Should().BeFalse();
    }
}
