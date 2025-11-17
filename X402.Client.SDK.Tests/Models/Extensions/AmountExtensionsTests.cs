using System.Numerics;
using FluentAssertions;
using X402.Client.SDK.Models.Extensions;

namespace X402.Client.SDK.Tests.Models.Extensions;

/// <summary>
/// Tests for AmountExtensions string and decimal conversions.
/// </summary>
public class AmountExtensionsTests
{
    [Theory]
    [InlineData("0.0001", 6, "100")]           // USDC example
    [InlineData("1.0", 18, "1000000000000000000")] // 1 ETH/DAI
    [InlineData("0.5", 6, "500000")]           // 0.5 USDC
    [InlineData("123.456", 6, "123456000")]    // Larger amount
    public void String_ToSmallestUnit_ShouldConvertCorrectly(string amount, int decimals, string expected)
    {
        // Act
        var result = amount.ToSmallestUnit(decimals);

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("100", 6, "0.0001")]           // USDC example
    [InlineData("1000000000000000000", 18, "1")] // 1 ETH/DAI
    [InlineData("500000", 6, "0.5")]           // 0.5 USDC
    [InlineData("123456000", 6, "123.456")]    // Larger amount
    public void String_ToHumanReadable_ShouldConvertCorrectly(string smallestUnit, int decimals, string expected)
    {
        // Act
        var result = smallestUnit.ToHumanReadable(decimals);

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("")]
    [InlineData("  ")]
    public void String_ToSmallestUnit_WithInvalidAmount_ShouldThrow(string amount)
    {
        // Act
        var act = () => amount.ToSmallestUnit(6);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Amount must be a positive decimal number");
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(19)]
    public void String_ToSmallestUnit_WithInvalidDecimals_ShouldThrow(int decimals)
    {
        // Act
        var act = () => "1.0".ToSmallestUnit(decimals);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Decimals must be between 0 and 18*");
    }

    [Theory]
    [InlineData(0.0001, 6, "100")]
    [InlineData(1.0, 18, "1000000000000000000")]
    [InlineData(0.5, 6, "500000")]
    public void Decimal_ToSmallestUnit_ShouldConvertCorrectly(decimal amount, int decimals, string expected)
    {
        // Act
        var result = amount.ToSmallestUnit(decimals);

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void Decimal_ToSmallestUnit_WithNegativeAmount_ShouldThrow()
    {
        // Arrange
        decimal amount = -1.0m;

        // Act
        var act = () => amount.ToSmallestUnit(6);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Amount cannot be negative");
    }

    [Theory]
    [InlineData("0.0001", "USDC", "0.0001 USDC")]
    [InlineData("1.5", "ETH", "1.5 ETH")]
    [InlineData("100", "DAI", "100 DAI")]
    public void WithSymbol_ShouldFormatCorrectly(string amount, string symbol, string expected)
    {
        // Act
        var result = amount.WithSymbol(symbol);

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("0.0001", true)]
    [InlineData("1.5", true)]
    [InlineData("0", false)]
    [InlineData("-1", false)]
    [InlineData("", false)]
    [InlineData("abc", false)]
    public void IsValidAmount_ShouldValidateCorrectly(string amount, bool expected)
    {
        // Act
        var result = amount.IsValidAmount();

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("100", true)]
    [InlineData("0", true)]
    [InlineData("1000000000000000000", true)]
    [InlineData("-1", false)]
    [InlineData("", false)]
    [InlineData("12.5", false)]
    [InlineData("abc", false)]
    public void IsValidSmallestUnit_ShouldValidateCorrectly(string value, bool expected)
    {
        // Act
        var result = value.IsValidSmallestUnit();

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void RoundTrip_String_ShouldPreserveValue()
    {
        // Arrange
        string original = "123.456789";
        int decimals = 6;

        // Act
        var smallestUnit = original.ToSmallestUnit(decimals);
        var roundTrip = smallestUnit.ToHumanReadable(decimals);

        // Assert
        decimal.Parse(roundTrip).Should().BeApproximately(decimal.Parse(original), 0.000001m);
    }

    [Fact]
    public void ToHumanReadable_ShouldTrimTrailingZeros()
    {
        // Arrange
        string smallestUnit = "1000000"; // 1.0 USDC (6 decimals)

        // Act
        var result = smallestUnit.ToHumanReadable(6);

        // Assert
        result.Should().Be("1");
        result.Should().NotEndWith(".0");
    }
}
