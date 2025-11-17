using FluentAssertions;
using X402.Client.SDK.Models;
using X402.Client.SDK.Models.Enums;
using X402.Client.SDK.Tests.Payment.TestHelpers;
using X402.Client.SDK.Wallet;

namespace X402.Client.SDK.Tests.Wallet;

/// <summary>
/// Integration tests for PrivateKeyWalletProvider.
/// Tests the complete payment signing flow using PaymentEngine.
/// </summary>
public class PrivateKeyWalletProviderTests
{
    [Fact]
    public async Task SignPaymentAsync_WithValidInputs_ReturnsSignedPayment()
    {
        // Arrange
        var walletProvider = new PrivateKeyWalletProvider(Eip712TestVectors.TestPrivateKey);

        var paymentRequirement = CreateTestPaymentRequirement("base-sepolia");
        var selectedToken = new TokenOption
        {
            Network = "base-sepolia",
            AssetContract = Eip712TestVectors.UsdcContractAddress,
            Symbol = "USDC",
            TokenName = "USD Coin",
            TokenDecimals = 6,
            Recipient = Eip712TestVectors.TestRecipient
        };

        // Act
        var signedPayment = await walletProvider.SignPaymentAsync(
            paymentRequirement,
            selectedToken);

        // Assert
        signedPayment.Should().NotBeNull();
        signedPayment.X402Version.Should().Be(1);
        signedPayment.Scheme.Should().Be("eip3009");
        signedPayment.Network.Should().Be("base-sepolia");

        // Payload should be properly signed
        signedPayment.Payload.Should().NotBeNull();
        signedPayment.Payload.From.Should().Be(Eip712TestVectors.TestAddress);
        signedPayment.Payload.To.Should().Be(paymentRequirement.Recipient);
        signedPayment.Payload.V.Should().Match(v => v == 27 || v == 28);
        signedPayment.Payload.R.Should().HaveLength(66);
        signedPayment.Payload.S.Should().HaveLength(66);
    }

    [Fact]
    public async Task SignPaymentAsync_DifferentNetworks_ProduceDifferentSignatures()
    {
        // Arrange
        var walletProvider = new PrivateKeyWalletProvider(Eip712TestVectors.TestPrivateKey);

        var basePayment = CreateTestPaymentRequirement("base-sepolia");
        var ethereumPayment = CreateTestPaymentRequirement("ethereum-sepolia");

        var selectedToken = new TokenOption
        {
            Network = "base-sepolia",
            AssetContract = Eip712TestVectors.UsdcContractAddress,
            Symbol = "USDC",
            TokenName = "USD Coin",
            TokenDecimals = 6,
            Recipient = Eip712TestVectors.TestRecipient
        };

        // Act
        var baseSignature = await walletProvider.SignPaymentAsync(basePayment, selectedToken);
        var ethereumSignature = await walletProvider.SignPaymentAsync(ethereumPayment, selectedToken);

        // Assert - different networks should produce different signatures
        baseSignature.Network.Should().Be("base-sepolia");
        ethereumSignature.Network.Should().Be("ethereum-sepolia");

        (baseSignature.Payload.R == ethereumSignature.Payload.R &&
         baseSignature.Payload.S == ethereumSignature.Payload.S)
            .Should().BeFalse("different networks should produce different signatures due to domain separator");
    }

    [Fact]
    public async Task SignPaymentAsync_WithUnsupportedNetwork_ThrowsArgumentException()
    {
        // Arrange
        var walletProvider = new PrivateKeyWalletProvider(Eip712TestVectors.TestPrivateKey);
        var paymentRequirement = CreateTestPaymentRequirement("unsupported-network");
        var selectedToken = CreateTestToken();

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(async () =>
            await walletProvider.SignPaymentAsync(paymentRequirement, selectedToken));

        exception.Message.Should().Contain("Unsupported network");
    }

    [Fact]
    public async Task SignPaymentAsync_WithMismatchedToken_ThrowsArgumentException()
    {
        // Arrange
        var walletProvider = new PrivateKeyWalletProvider(Eip712TestVectors.TestPrivateKey);
        var paymentRequirement = CreateTestPaymentRequirement("base-sepolia");

        // Create token with different symbol than requirement
        var wrongToken = new TokenOption
        {
            Network = "base-sepolia",
            AssetContract = "0x6B175474E89094C44Da98b954EedeAC495271d0F",
            Symbol = "DAI", // Wrong token!
            TokenName = "Dai Stablecoin",
            TokenDecimals = 18,
            Recipient = Eip712TestVectors.TestRecipient
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(async () =>
            await walletProvider.SignPaymentAsync(paymentRequirement, wrongToken));

        exception.Message.Should().Contain("does not match payment requirement");
    }

    [Fact]
    public async Task SignPaymentAsync_WithNullPaymentRequirement_ThrowsArgumentNullException()
    {
        // Arrange
        var walletProvider = new PrivateKeyWalletProvider(Eip712TestVectors.TestPrivateKey);
        var selectedToken = CreateTestToken();

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
            await walletProvider.SignPaymentAsync(null!, selectedToken));
    }

    [Fact]
    public async Task SignPaymentAsync_WithNullToken_ThrowsArgumentNullException()
    {
        // Arrange
        var walletProvider = new PrivateKeyWalletProvider(Eip712TestVectors.TestPrivateKey);
        var paymentRequirement = CreateTestPaymentRequirement("base-sepolia");

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
            await walletProvider.SignPaymentAsync(paymentRequirement, null!));
    }

    [Fact]
    public async Task GetAddressAsync_ReturnsCorrectAddress()
    {
        // Arrange
        var walletProvider = new PrivateKeyWalletProvider(Eip712TestVectors.TestPrivateKey);

        // Act
        var address = await walletProvider.GetAddressAsync();

        // Assert
        address.Should().BeEquivalentTo(Eip712TestVectors.TestAddress);
    }

    [Fact]
    public void Constructor_WithInvalidPrivateKey_ThrowsArgumentException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new PrivateKeyWalletProvider("invalid-key"));
    }

    [Fact]
    public void Constructor_WithNullPrivateKey_ThrowsArgumentException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new PrivateKeyWalletProvider(null!));
    }

    [Fact]
    public void Constructor_WithEmptyPrivateKey_ThrowsArgumentException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new PrivateKeyWalletProvider(string.Empty));
    }

    [Fact]
    public async Task SignPaymentAsync_AmountConversion_ConvertsToSmallestUnit()
    {
        // Arrange
        var walletProvider = new PrivateKeyWalletProvider(Eip712TestVectors.TestPrivateKey);
        var paymentRequirement = CreateTestPaymentRequirement("base-sepolia", maxAmount: "1.5");
        var selectedToken = CreateTestToken(decimals: 6);

        // Act
        var signedPayment = await walletProvider.SignPaymentAsync(paymentRequirement, selectedToken);

        // Assert - 1.5 USDC with 6 decimals = 1500000
        signedPayment.Payload.Value.Should().Be("1500000");
    }

    // Helper methods
    private static PaymentRequirement CreateTestPaymentRequirement(
        string network,
        string maxAmount = "0.0001")
    {
        return new PaymentRequirement
        {
            X402Version = 1,
            Scheme = "eip3009",
            Network = network,
            MaxAmountRequired = maxAmount,
            Resource = "/v1/test",
            Description = "Test payment",
            MimeType = "application/json",
            Recipient = Eip712TestVectors.TestRecipient,
            ValidBefore = DateTimeOffset.UtcNow.AddMinutes(5).ToUnixTimeSeconds(),
            AssetContract = Eip712TestVectors.UsdcContractAddress,
            Metadata = new TokenMetadata
            {
                TokenSymbol = "USDC",
                TokenName = "USD Coin",
                TokenDecimals = 6
            }
        };
    }

    private static TokenOption CreateTestToken(int decimals = 6)
    {
        return new TokenOption
        {
            Network = "base-sepolia",
            AssetContract = Eip712TestVectors.UsdcContractAddress,
            Symbol = "USDC",
            TokenName = "USD Coin",
            TokenDecimals = decimals,
            Recipient = Eip712TestVectors.TestRecipient
        };
    }
}
