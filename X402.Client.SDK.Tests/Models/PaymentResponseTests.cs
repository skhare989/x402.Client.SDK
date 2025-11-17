using System.Text.Json;
using FluentAssertions;
using X402.Client.SDK.Models;

namespace X402.Client.SDK.Tests.Models;

/// <summary>
/// Tests for PaymentResponse validation and serialization.
/// </summary>
public class PaymentResponseTests
{
    private const string ValidTxHash = "0x1a2b3c4d5e6f7890abcdef1234567890abcdef1234567890abcdef1234567890";

    [Fact]
    public void Validate_WithValidData_ShouldSucceed()
    {
        // Arrange
        var response = new PaymentResponse
        {
            TransactionHash = ValidTxHash,
            Status = "settled",
            Message = "Payment verified and settled"
        };

        // Act
        var result = response.Validate();

        // Assert
        result.IsValid.Should().BeTrue();
        result.ErrorMessage.Should().BeNull();
    }

    [Theory]
    [InlineData("settled")]
    [InlineData("pending")]
    [InlineData("failed")]
    public void Validate_WithValidStatuses_ShouldSucceed(string status)
    {
        // Arrange
        var response = new PaymentResponse
        {
            TransactionHash = ValidTxHash,
            Status = status,
            Message = $"Payment is {status}"
        };

        // Act
        var result = response.Validate();

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Validate_WithEmptyMessage_ShouldFail(string emptyMessage)
    {
        // Arrange
        var response = new PaymentResponse
        {
            TransactionHash = ValidTxHash,
            Status = "settled",
            Message = emptyMessage
        };

        // Act
        var result = response.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Message cannot be empty");
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Validate_WithEmptyStatus_ShouldFail(string emptyStatus)
    {
        // Arrange
        var response = new PaymentResponse
        {
            TransactionHash = ValidTxHash,
            Status = emptyStatus,
            Message = "Payment message"
        };

        // Act
        var result = response.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Status cannot be empty");
    }

    [Theory]
    [InlineData("")]
    [InlineData("0x123")]  // Too short
    [InlineData("1a2b3c4d5e6f7890")]  // Missing 0x and too short
    [InlineData("0xZZZZ3c4d5e6f7890")]  // Invalid hex
    public void Validate_WithInvalidTransactionHash_ShouldFail(string invalidHash)
    {
        // Arrange
        var response = new PaymentResponse
        {
            TransactionHash = invalidHash,
            Status = "settled",
            Message = "Payment settled"
        };

        // Act
        var result = response.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("TransactionHash must be a valid Ethereum transaction hash");
    }

    [Fact]
    public void Serialize_ShouldProduceCamelCaseJson()
    {
        // Arrange
        var response = new PaymentResponse
        {
            TransactionHash = ValidTxHash,
            Status = "settled",
            Message = "Payment verified and settled"
        };

        // Act
        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        // Assert
        json.Should().Contain("\"transactionHash\"");
        json.Should().Contain("\"status\"");
        json.Should().Contain("\"message\"");
        json.Should().NotContain("\"TransactionHash\"");
    }

    [Fact]
    public void Deserialize_ShouldParseCorrectly()
    {
        // Arrange
        var json = $$"""
        {
            "transactionHash": "{{ValidTxHash}}",
            "status": "settled",
            "message": "Payment verified and settled"
        }
        """;

        // Act
        var response = JsonSerializer.Deserialize<PaymentResponse>(json, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        // Assert
        response.Should().NotBeNull();
        response!.TransactionHash.Should().Be(ValidTxHash);
        response.Status.Should().Be("settled");
        response.Message.Should().Be("Payment verified and settled");
    }

    [Fact]
    public void RecordEquality_WithSameValues_ShouldBeEqual()
    {
        // Arrange
        var response1 = new PaymentResponse
        {
            TransactionHash = ValidTxHash,
            Status = "settled",
            Message = "Payment settled"
        };
        var response2 = new PaymentResponse
        {
            TransactionHash = ValidTxHash,
            Status = "settled",
            Message = "Payment settled"
        };

        // Act & Assert
        response1.Should().Be(response2);
    }

    [Fact]
    public void RecordEquality_WithDifferentValues_ShouldNotBeEqual()
    {
        // Arrange
        var response1 = new PaymentResponse
        {
            TransactionHash = ValidTxHash,
            Status = "settled",
            Message = "Payment settled"
        };
        var response2 = new PaymentResponse
        {
            TransactionHash = "0x9876543210fedcba9876543210fedcba9876543210fedcba9876543210fedcba",
            Status = "failed",
            Message = "Payment failed"
        };

        // Act & Assert
        response1.Should().NotBe(response2);
    }
}
