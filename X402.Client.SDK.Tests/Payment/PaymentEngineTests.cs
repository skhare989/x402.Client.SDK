using FluentAssertions;
using X402.Client.SDK.Exceptions;
using X402.Client.SDK.Models;
using X402.Client.SDK.Payment;
using X402.Client.SDK.Tests.Payment.TestHelpers;

namespace X402.Client.SDK.Tests.Payment;

/// <summary>
/// Unit tests for PaymentEngine EIP-712 signing functionality.
/// Tests basic signature generation, input validation, and deterministic behavior.
/// </summary>
public class PaymentEngineTests
{
    [Fact]
    public async Task SignPaymentAsync_WithValidInputs_ReturnsValidSignatureStructure()
    {
        // Arrange
        var transfer = Eip712TestVectors.CreateTestTransfer();

        // Act
        var result = await PaymentEngine.SignPaymentAsync(
            transfer,
            Eip712TestVectors.TestPrivateKey,
            Eip712TestVectors.ChainIds.Ethereum);

        // Assert
        result.Should().NotBeNull();
        result.From.Should().Be(transfer.From);
        result.To.Should().Be(transfer.To);
        result.Value.Should().Be(transfer.Value);
        result.ValidAfter.Should().Be(transfer.ValidAfter);
        result.ValidBefore.Should().Be(transfer.ValidBefore);
        result.Nonce.Should().Be(transfer.Nonce);

        // Signature components should be present
        result.V.Should().Match(v => v == 27 || v == 28, "V must be 27 or 28 for Ethereum signatures");
        result.R.Should().NotBeNullOrEmpty().And.HaveLength(66, "R should be 32 bytes (0x + 64 hex chars)");
        result.S.Should().NotBeNullOrEmpty().And.HaveLength(66, "S should be 32 bytes (0x + 64 hex chars)");
        result.R.Should().StartWith("0x");
        result.S.Should().StartWith("0x");
    }

    [Fact]
    public async Task SignPaymentAsync_WithPrivateKeyPrefix_AcceptsBothFormats()
    {
        // Arrange
        var transfer = Eip712TestVectors.CreateTestTransfer();

        // Act - with 0x prefix
        var resultWithPrefix = await PaymentEngine.SignPaymentAsync(
            transfer,
            Eip712TestVectors.TestPrivateKeyWithPrefix,
            Eip712TestVectors.ChainIds.Ethereum);

        // Act - without prefix
        var resultWithoutPrefix = await PaymentEngine.SignPaymentAsync(
            transfer,
            Eip712TestVectors.TestPrivateKey,
            Eip712TestVectors.ChainIds.Ethereum);

        // Assert - both should produce identical signatures (same key, same data)
        resultWithPrefix.Should().BeEquivalentTo(resultWithoutPrefix);
    }

    [Fact]
    public async Task SignPaymentAsync_WithSameInputs_ProducesSameSignature()
    {
        // Arrange - determinism test
        var transfer = Eip712TestVectors.CreateTestTransfer();

        // Act
        var result1 = await PaymentEngine.SignPaymentAsync(
            transfer,
            Eip712TestVectors.TestPrivateKey,
            Eip712TestVectors.ChainIds.Ethereum);

        var result2 = await PaymentEngine.SignPaymentAsync(
            transfer,
            Eip712TestVectors.TestPrivateKey,
            Eip712TestVectors.ChainIds.Ethereum);

        // Assert - signatures should be identical (deterministic signing)
        result1.V.Should().Be(result2.V);
        result1.R.Should().Be(result2.R);
        result1.S.Should().Be(result2.S);
    }

    [Fact]
    public async Task SignPaymentAsync_WithDifferentChainIds_ProducesDifferentSignatures()
    {
        // Arrange
        var transfer = Eip712TestVectors.CreateTestTransfer();

        // Act
        var ethereumSignature = await PaymentEngine.SignPaymentAsync(
            transfer,
            Eip712TestVectors.TestPrivateKey,
            Eip712TestVectors.ChainIds.Ethereum);

        var baseSignature = await PaymentEngine.SignPaymentAsync(
            transfer,
            Eip712TestVectors.TestPrivateKey,
            Eip712TestVectors.ChainIds.Base);

        // Assert - chain ID affects domain separator, so signatures should differ
        (ethereumSignature.R == baseSignature.R && ethereumSignature.S == baseSignature.S)
            .Should().BeFalse("different chain IDs should produce different signatures");
    }

    [Fact]
    public async Task SignPaymentAsync_WithDifferentNonces_ProducesDifferentSignatures()
    {
        // Arrange
        var transfer1 = Eip712TestVectors.CreateTestTransferWithUniqueNonce();
        var transfer2 = Eip712TestVectors.CreateTestTransferWithUniqueNonce();

        // Act
        var signature1 = await PaymentEngine.SignPaymentAsync(
            transfer1,
            Eip712TestVectors.TestPrivateKey,
            Eip712TestVectors.ChainIds.Ethereum);

        var signature2 = await PaymentEngine.SignPaymentAsync(
            transfer2,
            Eip712TestVectors.TestPrivateKey,
            Eip712TestVectors.ChainIds.Ethereum);

        // Assert
        transfer1.Nonce.Should().NotBe(transfer2.Nonce, "nonces should be different");
        (signature1.R == signature2.R && signature1.S == signature2.S)
            .Should().BeFalse("different nonces should produce different signatures");
    }

    [Fact]
    public async Task SignPaymentAsync_WithDifferentAmounts_ProducesDifferentSignatures()
    {
        // Arrange
        var transfer1 = Eip712TestVectors.CreateTestTransfer(value: "1000000");
        var transfer2 = Eip712TestVectors.CreateTestTransfer(value: "2000000");

        // Act
        var signature1 = await PaymentEngine.SignPaymentAsync(
            transfer1,
            Eip712TestVectors.TestPrivateKey,
            Eip712TestVectors.ChainIds.Ethereum);

        var signature2 = await PaymentEngine.SignPaymentAsync(
            transfer2,
            Eip712TestVectors.TestPrivateKey,
            Eip712TestVectors.ChainIds.Ethereum);

        // Assert
        (signature1.R == signature2.R && signature1.S == signature2.S)
            .Should().BeFalse("different amounts should produce different signatures");
    }

    [Fact]
    public async Task SignPaymentAsync_WithInvalidPrivateKey_ThrowsArgumentException()
    {
        // Arrange
        var transfer = Eip712TestVectors.CreateTestTransfer();
        var invalidKey = "not-a-valid-hex-key";

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(async () =>
            await PaymentEngine.SignPaymentAsync(
                transfer,
                invalidKey,
                Eip712TestVectors.ChainIds.Ethereum));
    }

    [Fact]
    public async Task SignPaymentAsync_WithNullTransfer_ThrowsArgumentNullException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
            await PaymentEngine.SignPaymentAsync(
                null!,
                Eip712TestVectors.TestPrivateKey,
                Eip712TestVectors.ChainIds.Ethereum));
    }

    [Fact]
    public async Task SignPaymentAsync_WithNullPrivateKey_ThrowsArgumentNullException()
    {
        // Arrange
        var transfer = Eip712TestVectors.CreateTestTransfer();

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
            await PaymentEngine.SignPaymentAsync(
                transfer,
                null!,
                Eip712TestVectors.ChainIds.Ethereum));
    }

    [Fact]
    public async Task SignPaymentAsync_WithEmptyPrivateKey_ThrowsArgumentNullException()
    {
        // Arrange
        var transfer = Eip712TestVectors.CreateTestTransfer();

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
            await PaymentEngine.SignPaymentAsync(
                transfer,
                string.Empty,
                Eip712TestVectors.ChainIds.Ethereum));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public async Task SignPaymentAsync_WithInvalidChainId_ThrowsArgumentException(int invalidChainId)
    {
        // Arrange
        var transfer = Eip712TestVectors.CreateTestTransfer();

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(async () =>
            await PaymentEngine.SignPaymentAsync(
                transfer,
                Eip712TestVectors.TestPrivateKey,
                invalidChainId));
    }

    [Fact]
    public async Task SignPaymentAsync_WithInvalidTransferData_ThrowsArgumentException()
    {
        // Arrange - create transfer with invalid data (expired)
        var expiredTransfer = new Eip3009Transfer
        {
            From = Eip712TestVectors.TestAddress,
            To = Eip712TestVectors.UsdcContractAddress,
            Value = "1000000",
            ValidAfter = 0,
            ValidBefore = DateTimeOffset.UtcNow.AddDays(-1).ToUnixTimeSeconds(), // Expired!
            Nonce = Eip712TestVectors.TestNonce
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(async () =>
            await PaymentEngine.SignPaymentAsync(
                expiredTransfer,
                Eip712TestVectors.TestPrivateKey,
                Eip712TestVectors.ChainIds.Ethereum));

        exception.Message.Should().Contain("Invalid transfer data");
    }

    [Fact]
    public async Task SignPaymentAsync_SignatureFormat_IsValid()
    {
        // Arrange
        var transfer = Eip712TestVectors.CreateTestTransfer();

        // Act
        var payload = await PaymentEngine.SignPaymentAsync(
            transfer,
            Eip712TestVectors.TestPrivateKey,
            Eip712TestVectors.ChainIds.Ethereum);

        // Assert - use helper to validate format
        var signature = new Eip3009Signature
        {
            V = payload.V,
            R = payload.R,
            S = payload.S
        };

        SignatureVerifier.IsValidSignatureFormat(signature).Should().BeTrue();
    }

    [Fact]
    public async Task SignPaymentAsync_WithMultipleChainIds_AllProduceValidSignatures()
    {
        // Arrange
        var transfer = Eip712TestVectors.CreateTestTransfer();
        var chainIds = new[]
        {
            Eip712TestVectors.ChainIds.Ethereum,
            Eip712TestVectors.ChainIds.Base,
            Eip712TestVectors.ChainIds.Polygon,
            Eip712TestVectors.ChainIds.Sepolia
        };

        // Act & Assert
        foreach (var chainId in chainIds)
        {
            var payload = await PaymentEngine.SignPaymentAsync(
                transfer,
                Eip712TestVectors.TestPrivateKey,
                chainId);

            payload.Should().NotBeNull();
            payload.V.Should().BeOneOf((byte)27, (byte)28);
            payload.R.Should().HaveLength(66);
            payload.S.Should().HaveLength(66);
        }
    }
}
