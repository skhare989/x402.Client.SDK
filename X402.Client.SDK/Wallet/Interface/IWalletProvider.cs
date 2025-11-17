using X402.Client.SDK.Models;

namespace X402.Client.SDK.Wallet.Interface;

/// <summary>
/// Interface for wallet providers that can sign x402 payments.
/// Implementations handle private key management and EIP-712 signature generation.
/// </summary>
public interface IWalletProvider
{
    /// <summary>
    /// Gets the Ethereum address of the wallet (with 0x prefix).
    /// </summary>
    /// <returns>The wallet's Ethereum address in EIP-55 checksum format.</returns>
    Task<string> GetAddressAsync();

    /// <summary>
    /// Signs a payment requirement using EIP-712 typed data signature.
    /// </summary>
    /// <param name="paymentRequirement">The payment requirement to sign.</param>
    /// <param name="selectedToken">The token option selected for payment.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A signed payment ready for submission to the x402 server.</returns>
    /// <exception cref="ArgumentNullException">Thrown if paymentRequirement or selectedToken is null.</exception>
    /// <exception cref="InvalidOperationException">Thrown if signing fails.</exception>
    Task<SignedPayment> SignPaymentAsync(
        PaymentRequirement paymentRequirement,
        TokenOption selectedToken,
        CancellationToken cancellationToken = default);
}
