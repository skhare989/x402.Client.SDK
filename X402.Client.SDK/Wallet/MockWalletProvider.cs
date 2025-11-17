using X402.Client.SDK.Models;
using X402.Client.SDK.Models.Extensions;
using X402.Client.SDK.Wallet.Interface;

namespace X402.Client.SDK.Wallet;

/// <summary>
/// Mock wallet provider for testing and development.
/// Returns predictable signatures without requiring a real private key.
/// WARNING: DO NOT use in production. This provider generates INVALID signatures.
/// </summary>
public class MockWalletProvider : IWalletProvider
{
    private readonly string _mockAddress;

    /// <summary>
    /// Initializes a new instance of the MockWalletProvider.
    /// </summary>
    /// <param name="mockAddress">The mock Ethereum address to use. If null, uses a default test address.</param>
    public MockWalletProvider(string? mockAddress = null)
    {
        _mockAddress = mockAddress ?? "0x742d35Cc6634C0532925a3b844Bc9e7595f0bEb7";

        if (!_mockAddress.IsValidEthereumAddress())
            throw new ArgumentException("Mock address must be a valid Ethereum address", nameof(mockAddress));
    }

    /// <inheritdoc />
    public Task<string> GetAddressAsync()
    {
        return Task.FromResult(_mockAddress);
    }

    /// <inheritdoc />
    public Task<SignedPayment> SignPaymentAsync(
        PaymentRequirement paymentRequirement,
        TokenOption selectedToken,
        CancellationToken cancellationToken = default)
    {
        if (paymentRequirement == null)
            throw new ArgumentNullException(nameof(paymentRequirement));
        if (selectedToken == null)
            throw new ArgumentNullException(nameof(selectedToken));

        // Validate payment requirement
        var validation = paymentRequirement.Validate();
        if (!validation.IsValid)
            throw new ArgumentException($"Invalid payment requirement: {validation.ErrorMessage}", nameof(paymentRequirement));

        // Validate selected token matches requirement
        if (selectedToken.Symbol != paymentRequirement.Metadata.TokenSymbol)
            throw new ArgumentException("Selected token does not match payment requirement");

        // Create mock EIP-3009 transfer data
        var nonce = Eip3009Extensions.GenerateNonce();
        var validAfter = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var validBefore = paymentRequirement.ValidBefore;

        var transfer = new Eip3009Transfer
        {
            From = _mockAddress,
            To = paymentRequirement.Recipient,
            Value = paymentRequirement.MaxAmountRequired.ToSmallestUnit(selectedToken.TokenDecimals),
            ValidAfter = validAfter,
            ValidBefore = validBefore,
            Nonce = nonce
        };

        // Generate mock signature (NOT CRYPTOGRAPHICALLY VALID)
        var mockSignature = new Eip3009Signature
        {
            V = 27,
            R = "0x1234567890abcdef1234567890abcdef1234567890abcdef1234567890abcdef",
            S = "0xfedcba0987654321fedcba0987654321fedcba0987654321fedcba0987654321"
        };

        // Create payload using the helper method
        var payload = Eip3009Payload.FromTransferAndSignature(transfer, mockSignature);

        // Create signed payment using the helper method
        var signedPayment = SignedPayment.FromRequirementAndPayload(paymentRequirement, payload);

        return Task.FromResult(signedPayment);
    }
}
