using System.Security.Cryptography;

namespace X402.Client.SDK.Models.Extensions;

/// <summary>
/// Extension methods for EIP-3009 payment operations.
/// Provides utilities for nonce generation, payload creation, and EIP-712 formatting.
/// </summary>
public static class Eip3009Extensions
{
    /// <summary>
    /// Generates a cryptographically secure random 32-byte nonce.
    /// Returns a hex string with 0x prefix (66 characters total).
    /// </summary>
    /// <returns>Random 32-byte nonce as hex string.</returns>
    public static string GenerateNonce()
    {
        var nonceBytes = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(nonceBytes);

        return $"0x{Convert.ToHexString(nonceBytes).ToLowerInvariant()}";
    }

    /// <summary>
    /// Validates a nonce format.
    /// </summary>
    /// <param name="nonce">The nonce to validate.</param>
    /// <returns>True if nonce is a valid 32-byte hex string, false otherwise.</returns>
    public static bool IsValidNonce(string? nonce) =>
        !string.IsNullOrWhiteSpace(nonce) &&
        nonce.StartsWith("0x") &&
        nonce.Length == 66 &&
        nonce[2..].All(c => char.IsAsciiHexDigit(c));

    // Extension block for PaymentRequirement
    extension(PaymentRequirement requirement)
    {
        /// <summary>
        /// Creates an Eip3009Transfer from a PaymentRequirement.
        /// Fills in payment details from the requirement and generates a fresh nonce.
        /// </summary>
        /// <param name="payerAddress">The payer's wallet address.</param>
        /// <returns>An unsigned Eip3009Transfer ready to be signed.</returns>
        public Eip3009Transfer ToTransfer(string payerAddress)
        {
            // Convert human-readable amount to smallest unit
            var smallestUnitAmount = requirement.MaxAmountRequired
                .ToSmallestUnit(requirement.Metadata.TokenDecimals);

            return new Eip3009Transfer
            {
                From = payerAddress,
                To = requirement.Recipient,
                Value = smallestUnitAmount,
                ValidAfter = 0, // Valid immediately
                ValidBefore = requirement.ValidBefore,
                Nonce = GenerateNonce()
            };
        }
    }

    // Extension block for Eip3009Transfer
    extension(Eip3009Transfer transfer)
    {
        /// <summary>
        /// Checks if a transfer has expired based on current time.
        /// </summary>
        /// <returns>True if the transfer has expired, false otherwise.</returns>
        public bool IsExpired()
        {
            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            return transfer.ValidBefore < now;
        }

        /// <summary>
        /// Checks if a transfer is currently valid (not expired and past validAfter).
        /// </summary>
        /// <returns>True if the transfer is currently valid, false otherwise.</returns>
        public bool IsCurrentlyValid()
        {
            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            return now >= transfer.ValidAfter && now < transfer.ValidBefore;
        }

        /// <summary>
        /// Gets the time remaining until a transfer expires.
        /// </summary>
        /// <returns>Time remaining, or TimeSpan.Zero if expired.</returns>
        public TimeSpan TimeUntilExpiry()
        {
            var expiryTime = DateTimeOffset.FromUnixTimeSeconds(transfer.ValidBefore);
            var remaining = expiryTime - DateTimeOffset.UtcNow;

            return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
        }

        /// <summary>
        /// Gets the human-readable amount from a transfer.
        /// Converts the smallest unit value back to decimal format.
        /// </summary>
        /// <param name="decimals">Number of decimal places for the token.</param>
        /// <returns>Human-readable amount.</returns>
        public string GetHumanReadableAmount(int decimals) =>
            transfer.Value.ToHumanReadable(decimals);

        /// <summary>
        /// Creates a payload from a transfer and signature.
        /// </summary>
        /// <param name="signature">The signature components.</param>
        /// <returns>A complete signed payload.</returns>
        public Eip3009Payload ToPayload(Eip3009Signature signature) =>
            Eip3009Payload.FromTransferAndSignature(transfer, signature);
    }

    // Extension block for Eip3009Payload
    extension(Eip3009Payload payload)
    {
        /// <summary>
        /// Checks if a payload has expired.
        /// </summary>
        /// <returns>True if expired, false otherwise.</returns>
        public bool IsExpired()
        {
            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            return payload.ValidBefore < now;
        }

        /// <summary>
        /// Gets the human-readable amount from a payload.
        /// </summary>
        /// <param name="decimals">Number of decimal places for the token.</param>
        /// <returns>Human-readable amount.</returns>
        public string GetHumanReadableAmount(int decimals) =>
            payload.Value.ToHumanReadable(decimals);
    }
}
