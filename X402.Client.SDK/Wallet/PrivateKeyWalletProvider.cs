using Nethereum.Signer;
using X402.Client.SDK.Models;
using X402.Client.SDK.Models.Extensions;
using X402.Client.SDK.Payment;
using X402.Client.SDK.Wallet.Interface;

namespace X402.Client.SDK.Wallet;

/// <summary>
/// Wallet provider that uses a raw private key for signing x402 payments.
/// Suitable for server-side applications and automated services.
/// WARNING: Store private keys securely. Never commit private keys to source control.
/// </summary>
public class PrivateKeyWalletProvider : IWalletProvider
{
    private readonly EthECKey _ecKey;
    private readonly string _privateKey;
    private readonly string _address;

    /// <summary>
    /// Initializes a new instance of the PrivateKeyWalletProvider.
    /// </summary>
    /// <param name="privateKey">The Ethereum private key (with or without 0x prefix).</param>
    /// <exception cref="ArgumentException">Thrown if the private key is invalid.</exception>
    public PrivateKeyWalletProvider(string privateKey)
    {
        if (string.IsNullOrWhiteSpace(privateKey))
            throw new ArgumentException("Private key cannot be null or empty", nameof(privateKey));

        try
        {
            // Remove 0x prefix if present
            var cleanPrivateKey = privateKey.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
                ? privateKey[2..]
                : privateKey;

            // Validate hex format and length (64 chars = 32 bytes)
            if (cleanPrivateKey.Length != 64 || !IsHexString(cleanPrivateKey))
                throw new ArgumentException("Private key must be a 64-character hex string (32 bytes)", nameof(privateKey));

            _privateKey = cleanPrivateKey;
            _ecKey = new EthECKey(cleanPrivateKey);
            _address = _ecKey.GetPublicAddress().ToChecksumAddress();
        }
        catch (Exception ex) when (ex is not ArgumentException)
        {
            throw new ArgumentException("Invalid private key format", nameof(privateKey), ex);
        }
    }

    /// <inheritdoc />
    public Task<string> GetAddressAsync()
    {
        return Task.FromResult(_address);
    }

    /// <inheritdoc />
    public async Task<SignedPayment> SignPaymentAsync(
        PaymentRequirement paymentRequirement,
        TokenOption selectedToken,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(paymentRequirement);
        ArgumentNullException.ThrowIfNull(selectedToken);

        // Validate payment requirement
        var validation = paymentRequirement.Validate();
        if (!validation.IsValid)
            throw new ArgumentException($"Invalid payment requirement: {validation.ErrorMessage}", nameof(paymentRequirement));

        // Validate selected token matches requirement
        if (selectedToken.Symbol != paymentRequirement.Metadata.TokenSymbol)
            throw new ArgumentException("Selected token does not match payment requirement");

        // Create EIP-3009 transfer data
        var nonce = Eip3009Extensions.GenerateNonce();
        var validAfter = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var validBefore = paymentRequirement.ValidBefore;

        var transfer = new Eip3009Transfer
        {
            From = _address,
            To = paymentRequirement.Recipient,
            Value = paymentRequirement.MaxAmountRequired.ToSmallestUnit(selectedToken.TokenDecimals),
            ValidAfter = validAfter,
            ValidBefore = validBefore,
            Nonce = nonce
        };

        // Get chain ID from network name
        var chainId = paymentRequirement.GetChainId();
        if (chainId == null)
            throw new ArgumentException($"Unsupported network: {paymentRequirement.Network}", nameof(paymentRequirement));

        // Sign the transfer using PaymentEngine (EIP-712)
        var signedPayload = await PaymentEngine.SignPaymentAsync(
            transfer,
            _privateKey,
            chainId.Value);

        // Wrap in SignedPayment
        return new SignedPayment
        {
            X402Version = paymentRequirement.X402Version,
            Scheme = paymentRequirement.Scheme,
            Network = paymentRequirement.Network,
            Payload = signedPayload
        };
    }

    /// <summary>
    /// Validates if a string contains only hexadecimal characters.
    /// </summary>
    private static bool IsHexString(string value)
    {
        return value.All(c => (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F'));
    }
}
