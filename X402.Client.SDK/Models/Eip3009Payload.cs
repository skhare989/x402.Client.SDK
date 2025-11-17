using System.Text.Json.Serialization;

namespace X402.Client.SDK.Models;

/// <summary>
/// EIP-3009 payment payload combining transfer data and signature.
/// This is the complete payload sent in the X-PAYMENT header after signing.
/// Includes both the transfer authorization and the cryptographic signature.
/// </summary>
public record Eip3009Payload
{
    /// <summary>
    /// Payer's wallet address.
    /// </summary>
    [JsonPropertyName("from")]
    public required string From { get; init; }

    /// <summary>
    /// Recipient address.
    /// </summary>
    [JsonPropertyName("to")]
    public required string To { get; init; }

    /// <summary>
    /// Amount in smallest token unit.
    /// </summary>
    [JsonPropertyName("value")]
    public required string Value { get; init; }

    /// <summary>
    /// Valid after timestamp (Unix seconds).
    /// </summary>
    [JsonPropertyName("validAfter")]
    public required long ValidAfter { get; init; }

    /// <summary>
    /// Valid before timestamp (Unix seconds).
    /// </summary>
    [JsonPropertyName("validBefore")]
    public required long ValidBefore { get; init; }

    /// <summary>
    /// Nonce (32-byte hex string).
    /// </summary>
    [JsonPropertyName("nonce")]
    public required string Nonce { get; init; }

    /// <summary>
    /// Signature recovery identifier (27 or 28).
    /// </summary>
    [JsonPropertyName("v")]
    public required byte V { get; init; }

    /// <summary>
    /// Signature r component (32-byte hex string).
    /// </summary>
    [JsonPropertyName("r")]
    public required string R { get; init; }

    /// <summary>
    /// Signature s component (32-byte hex string).
    /// </summary>
    [JsonPropertyName("s")]
    public required string S { get; init; }

    /// <summary>
    /// Validates the payload.
    /// </summary>
    /// <returns>ValidationResult indicating whether the payload is valid.</returns>
    public ValidationResult Validate()
    {
        // Validate transfer data
        var transfer = new Eip3009Transfer
        {
            From = From,
            To = To,
            Value = Value,
            ValidAfter = ValidAfter,
            ValidBefore = ValidBefore,
            Nonce = Nonce
        };

        var transferValidation = transfer.Validate();
        if (!transferValidation.IsValid)
            return transferValidation;

        // Validate signature
        var signature = new Eip3009Signature { V = V, R = R, S = S };
        var signatureValidation = signature.Validate();
        if (!signatureValidation.IsValid)
            return signatureValidation;

        return ValidationResult.Success;
    }

    /// <summary>
    /// Creates an Eip3009Payload from a transfer and signature.
    /// </summary>
    /// <param name="transfer">The unsigned transfer data.</param>
    /// <param name="signature">The signature components.</param>
    /// <returns>A complete signed payload.</returns>
    public static Eip3009Payload FromTransferAndSignature(Eip3009Transfer transfer, Eip3009Signature signature) => new()
    {
        From = transfer.From,
        To = transfer.To,
        Value = transfer.Value,
        ValidAfter = transfer.ValidAfter,
        ValidBefore = transfer.ValidBefore,
        Nonce = transfer.Nonce,
        V = signature.V,
        R = signature.R,
        S = signature.S
    };
}
