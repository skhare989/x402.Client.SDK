using System.Text.Json.Serialization;

namespace X402.Client.SDK.Models;

/// <summary>
/// Complete signed payment ready to be sent in X-PAYMENT header.
/// Wraps the payment payload with protocol version, scheme, and network information.
/// Maps to the Go struct: Payment
/// </summary>
public record SignedPayment
{
    /// <summary>
    /// Protocol version (currently 1).
    /// </summary>
    [JsonPropertyName("x402Version")]
    public required int X402Version { get; init; }

    /// <summary>
    /// Payment scheme (e.g., "eip3009").
    /// </summary>
    [JsonPropertyName("scheme")]
    public required string Scheme { get; init; }

    /// <summary>
    /// Blockchain network (e.g., "base-sepolia").
    /// </summary>
    [JsonPropertyName("network")]
    public required string Network { get; init; }

    /// <summary>
    /// Payment payload (EIP-3009 transfer data + signature).
    /// The actual signed payment data specific to the scheme.
    /// </summary>
    [JsonPropertyName("payload")]
    public required Eip3009Payload Payload { get; init; }

    /// <summary>
    /// Validates the signed payment.
    /// </summary>
    /// <returns>ValidationResult indicating whether the payment is valid.</returns>
    public ValidationResult Validate()
    {
        if (X402Version != 1)
            return ValidationResult.Error("Unsupported x402 version (only version 1 is supported)");

        if (string.IsNullOrWhiteSpace(Scheme))
            return ValidationResult.Error("Scheme cannot be empty");

        if (Scheme.ToLowerInvariant() != "eip3009")
            return ValidationResult.Error("Only 'eip3009' scheme is currently supported");

        if (string.IsNullOrWhiteSpace(Network))
            return ValidationResult.Error("Network cannot be empty");

        var payloadValidation = Payload.Validate();
        if (!payloadValidation.IsValid)
            return payloadValidation;

        return ValidationResult.Success;
    }

    /// <summary>
    /// Creates a SignedPayment from a payment requirement and payload.
    /// </summary>
    /// <param name="requirement">The payment requirement from the 402 response.</param>
    /// <param name="payload">The signed EIP-3009 payload.</param>
    /// <returns>A complete signed payment.</returns>
    public static SignedPayment FromRequirementAndPayload(PaymentRequirement requirement, Eip3009Payload payload) => new()
    {
        X402Version = requirement.X402Version,
        Scheme = requirement.Scheme,
        Network = requirement.Network,
        Payload = payload
    };
}
