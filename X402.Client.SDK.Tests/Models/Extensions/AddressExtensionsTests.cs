using FluentAssertions;
using X402.Client.SDK.Models.Extensions;

namespace X402.Client.SDK.Tests.Models.Extensions;

/// <summary>
/// Tests for AddressExtensions methods.
/// </summary>
public class AddressExtensionsTests
{
    private const string ValidLowercase = "0x742d35cc6634c0532925a3b844bc9e7595f0beb7";
    private const string ValidMixedCase = "0x742d35Cc6634C0532925a3b844Bc9e7595f0bEb7";

    [Theory]
    [InlineData("0x742d35Cc6634C0532925a3b844Bc9e7595f0bEb7", true)]
    [InlineData("0x0000000000000000000000000000000000000000", true)]
    [InlineData("0xFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF", true)]
    [InlineData("", false)]
    [InlineData("742d35Cc6634C0532925a3b844Bc9e7595f0bEb7", false)]  // Missing 0x
    [InlineData("0x123", false)]  // Too short
    [InlineData("0xZZZZ35Cc6634C0532925a3b844Bc9e7595f0bEb7", false)]  // Invalid hex
    [InlineData("0x742d35Cc6634C0532925a3b844Bc9e7595f0bEb77", false)]  // Too long
    public void IsValidEthereumAddress_ShouldValidateCorrectly(string address, bool expected)
    {
        // Act
        var result = address.IsValidEthereumAddress();

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("0x742d35Cc6634C0532925a3b844Bc9e7595f0bEb7", "0x742d35cc6634c0532925a3b844bc9e7595f0beb7")]
    [InlineData("0xFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF", "0xffffffffffffffffffffffffffffffffffffffff")]
    [InlineData("0xABCDEF1234567890ABCDEF1234567890ABCDEF12", "0xabcdef1234567890abcdef1234567890abcdef12")]
    public void ToLowercase_ShouldConvertToLowercase(string input, string expected)
    {
        // Act
        var result = input.ToLowercase();

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("0x742d35Cc6634C0532925a3b844Bc9e7595f0bEb7", "0x742d...bEb7")]
    [InlineData("0x0000000000000000000000000000000000000000", "0x0000...0000")]
    [InlineData("0xFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF", "0xFFFF...FFFF")]
    public void Truncate_WithDefaultParameters_ShouldTruncateCorrectly(string address, string expected)
    {
        // Act
        var result = address.Truncate();

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("0x742d35Cc6634C0532925a3b844Bc9e7595f0bEb7", 6, 6, "0x742d35...f0bEb7")]
    [InlineData("0x742d35Cc6634C0532925a3b844Bc9e7595f0bEb7", 8, 4, "0x742d35Cc...bEb7")]
    [InlineData("0x742d35Cc6634C0532925a3b844Bc9e7595f0bEb7", 2, 2, "0x74...b7")]
    public void Truncate_WithCustomParameters_ShouldTruncateCorrectly(string address, int startChars, int endChars, string expected)
    {
        // Act
        var result = address.Truncate(startChars, endChars);

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void ToChecksumAddress_WithValidAddress_ShouldReturnChecksummed()
    {
        // Arrange
        var address = ValidLowercase;

        // Act
        var result = address.ToChecksumAddress();

        // Assert
        result.Should().StartWith("0x");
        result.Length.Should().Be(42);
        result.Should().NotBe(address);  // Should have some uppercase letters
    }

    [Fact]
    public void ToChecksumAddress_WithZeroAddress_ShouldHandleCorrectly()
    {
        // Arrange
        var address = "0x0000000000000000000000000000000000000000";

        // Act
        var result = address.ToChecksumAddress();

        // Assert
        result.Should().StartWith("0x");
        result.Length.Should().Be(42);
    }

    [Theory]
    [InlineData("")]
    [InlineData("invalid")]
    [InlineData("0x123")]
    public void ToChecksumAddress_WithInvalidAddress_ShouldThrow(string invalidAddress)
    {
        // Act
        var act = () => invalidAddress.ToChecksumAddress();

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Invalid Ethereum address format");
    }

    [Fact]
    public void Truncate_WithLongStartAndEndChars_ShouldReturnFullAddress()
    {
        // Arrange
        var address = "0x742d35Cc6634C0532925a3b844Bc9e7595f0bEb7";

        // Act - If startChars + endChars >= 40, returns full address
        var result = address.Truncate(20, 20);

        // Assert
        result.Should().Be(address);
    }

    [Fact]
    public void ToLowercase_WithInvalidAddress_ShouldThrow()
    {
        // Act
        var act = () => "".ToLowercase();

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Invalid Ethereum address format");
    }

    [Fact]
    public void IsValidEthereumAddress_WithNull_ShouldReturnFalse()
    {
        // Arrange
        string? nullAddress = null;

        // Act
        var result = nullAddress.IsValidEthereumAddress();

        // Assert
        result.Should().BeFalse();
    }
}
