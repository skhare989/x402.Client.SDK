namespace X402.Client.SDK.Models.Enums;

/// <summary>
/// Status of a payment transaction.
/// Indicates the current state of payment verification and settlement.
/// </summary>
public enum PaymentStatus
{
    /// <summary>
    /// Payment signature is valid but not yet settled on-chain.
    /// The payment authorization has been verified but the blockchain transaction is pending.
    /// </summary>
    Pending,

    /// <summary>
    /// Payment has been verified and settled on-chain.
    /// The transaction is confirmed on the blockchain and funds have been transferred.
    /// </summary>
    Settled,

    /// <summary>
    /// Payment failed verification or settlement.
    /// The payment signature was invalid or the blockchain transaction failed.
    /// </summary>
    Failed,

    /// <summary>
    /// Payment has expired based on validBefore timestamp.
    /// The payment authorization is no longer valid and cannot be used.
    /// </summary>
    Expired
}
