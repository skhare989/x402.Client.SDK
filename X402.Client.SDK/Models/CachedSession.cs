namespace X402.Client.SDK.Models;

/// <summary>
/// Cached payment session for reusing payments across multiple requests.
/// Used by SessionManager for in-memory caching to avoid re-signing for every request.
/// Sessions are valid until their expiration time or for a maximum of 5 minutes.
/// </summary>
public record CachedSession
{
    /// <summary>
    /// The signed payment that was successfully verified.
    /// Can be reused for subsequent requests to the same resource.
    /// </summary>
    public required SignedPayment Payment { get; init; }

    /// <summary>
    /// Payment receipt from server (if available).
    /// Contains the transaction hash and settlement status.
    /// </summary>
    public PaymentResponse? Receipt { get; init; }

    /// <summary>
    /// When this session expires (based on ValidBefore timestamp).
    /// After this time, the payment can no longer be used.
    /// </summary>
    public required DateTimeOffset ExpiresAt { get; init; }

    /// <summary>
    /// API endpoint this payment is valid for (e.g., "/v1/joke").
    /// Payments are typically scoped to specific resources.
    /// </summary>
    public required string Resource { get; init; }

    /// <summary>
    /// Checks if this session is still valid.
    /// </summary>
    public bool IsValid => DateTimeOffset.UtcNow < ExpiresAt;

    /// <summary>
    /// Time remaining until expiration.
    /// </summary>
    public TimeSpan TimeRemaining => ExpiresAt - DateTimeOffset.UtcNow;

    /// <summary>
    /// Validates the cached session.
    /// </summary>
    /// <returns>ValidationResult indicating whether the session is valid.</returns>
    public ValidationResult Validate()
    {
        var paymentValidation = Payment.Validate();
        if (!paymentValidation.IsValid)
            return paymentValidation;

        if (Receipt != null)
        {
            var receiptValidation = Receipt.Validate();
            if (!receiptValidation.IsValid)
                return receiptValidation;
        }

        if (ExpiresAt <= DateTimeOffset.UtcNow)
            return ValidationResult.Error("Session has expired");

        if (string.IsNullOrWhiteSpace(Resource))
            return ValidationResult.Error("Resource cannot be empty");

        return ValidationResult.Success;
    }

    /// <summary>
    /// Creates a cached session from a payment and requirement.
    /// </summary>
    /// <param name="payment">The signed payment.</param>
    /// <param name="requirement">The payment requirement from the 402 response.</param>
    /// <param name="receipt">Optional payment receipt from the server.</param>
    /// <returns>A new cached session.</returns>
    public static CachedSession FromPayment(SignedPayment payment, PaymentRequirement requirement, PaymentResponse? receipt = null)
    {
        var expiresAt = DateTimeOffset.FromUnixTimeSeconds(requirement.ValidBefore);

        // Cap session lifetime at 5 minutes for security
        var maxExpiry = DateTimeOffset.UtcNow.AddMinutes(5);
        if (expiresAt > maxExpiry)
            expiresAt = maxExpiry;

        return new CachedSession
        {
            Payment = payment,
            Receipt = receipt,
            ExpiresAt = expiresAt,
            Resource = requirement.Resource
        };
    }
}
