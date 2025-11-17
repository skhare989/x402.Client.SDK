namespace X402.Client.SDK.Models.Enums;

/// <summary>
/// Payment scheme used for authorization.
/// Defines how payments are signed and submitted to the blockchain.
/// </summary>
public enum PaymentScheme
{
    /// <summary>
    /// EIP-3009: Transfer With Authorization.
    /// Uses EIP-712 typed data signing for USDC and compatible tokens.
    /// Allows gasless transfers where the recipient pays gas fees.
    /// </summary>
    Eip3009
}
