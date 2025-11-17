using Nethereum.ABI.EIP712;
using Nethereum.Signer.EIP712;
using System.Numerics;
using X402.Client.SDK.Models;

namespace X402.Client.SDK.Tests.Payment.TestHelpers;

/// <summary>
/// Helper class for verifying EIP-712 signatures in tests.
/// Provides methods to recover signer addresses and validate signatures.
/// </summary>
public static class SignatureVerifier
{
    /// <summary>
    /// Recovers the signer's Ethereum address from an Eip3009Payload signature.
    /// </summary>
    /// <param name="payload">The signed payload containing transfer data and signature.</param>
    /// <param name="chainId">The chain ID used for the domain separator.</param>
    /// <param name="verifyingContract">The token contract address (defaults to payload.To).</param>
    /// <returns>The recovered Ethereum address of the signer.</returns>
    public static string RecoverSignerAddress(
        Eip3009Payload payload,
        int chainId,
        string? verifyingContract = null)
    {
        try
        {
            // Create the same domain used for signing
            var domain = new Domain
            {
                Name = "USD Coin",
                Version = "2",
                ChainId = chainId,
                VerifyingContract = verifyingContract ?? payload.To
            };

            // Create the typed data structure
            var typedData = new TypedData<Domain>
            {
                Domain = domain,
                Types = new Dictionary<string, MemberDescription[]>
                {
                    ["EIP712Domain"] = new[]
                    {
                        new MemberDescription { Name = "name", Type = "string" },
                        new MemberDescription { Name = "version", Type = "string" },
                        new MemberDescription { Name = "chainId", Type = "uint256" },
                        new MemberDescription { Name = "verifyingContract", Type = "address" }
                    },
                    ["TransferWithAuthorization"] = new[]
                    {
                        new MemberDescription { Name = "from", Type = "address" },
                        new MemberDescription { Name = "to", Type = "address" },
                        new MemberDescription { Name = "value", Type = "uint256" },
                        new MemberDescription { Name = "validAfter", Type = "uint256" },
                        new MemberDescription { Name = "validBefore", Type = "uint256" },
                        new MemberDescription { Name = "nonce", Type = "bytes32" }
                    }
                },
                PrimaryType = "TransferWithAuthorization"
            };

            // Create message from payload
            var message = new TransferMessage
            {
                From = payload.From,
                To = payload.To,
                Value = BigInteger.Parse(payload.Value),
                ValidAfter = payload.ValidAfter,
                ValidBefore = payload.ValidBefore,
                Nonce = ConvertNonceToBytes32(payload.Nonce)
            };

            // Reconstruct signature
            var signature = CombineSignature(payload.V, payload.R, payload.S);

            // Recover signer address
            var signer = new Eip712TypedDataSigner();
            var recoveredAddress = signer.RecoverFromSignatureV4(message, typedData, signature);

            return recoveredAddress;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                $"Failed to recover signer address from signature: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Validates that a signature's components are in the correct format.
    /// </summary>
    /// <param name="signature">The signature to validate.</param>
    /// <returns>True if the signature format is valid.</returns>
    public static bool IsValidSignatureFormat(Eip3009Signature signature)
    {
        // V must be 27 or 28
        if (signature.V != 27 && signature.V != 28)
            return false;

        // R and S must be 66 characters (0x + 64 hex chars)
        if (signature.R.Length != 66 || signature.S.Length != 66)
            return false;

        // R and S must be valid hex strings
        if (!IsValidHex(signature.R) || !IsValidHex(signature.S))
            return false;

        // Note: We don't validate low-s here - Nethereum/BouncyCastle guarantees it
        return true;
    }

    /// <summary>
    /// Validates that a signature matches the expected signer address.
    /// </summary>
    /// <param name="payload">The signed payload.</param>
    /// <param name="expectedSigner">The expected signer address.</param>
    /// <param name="chainId">The chain ID.</param>
    /// <returns>True if the signature is valid and matches the expected signer.</returns>
    public static bool IsSignatureValid(
        Eip3009Payload payload,
        string expectedSigner,
        int chainId)
    {
        try
        {
            var recoveredSigner = RecoverSignerAddress(payload, chainId);
            return string.Equals(recoveredSigner, expectedSigner, StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    private static string CombineSignature(byte v, string r, string s)
    {
        // Remove 0x prefix from r and s
        var rHex = r.StartsWith("0x") ? r[2..] : r;
        var sHex = s.StartsWith("0x") ? s[2..] : s;

        // Combine r + s + v
        return "0x" + rHex + sHex + v.ToString("x2");
    }

    private static byte[] ConvertNonceToBytes32(string nonce)
    {
        var normalized = nonce.StartsWith("0x") ? nonce[2..] : nonce;
        return Convert.FromHexString(normalized);
    }

    private static bool IsValidHex(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !value.StartsWith("0x"))
            return false;

        return value[2..].All(c => char.IsAsciiHexDigit(c));
    }

    /// <summary>
    /// Helper class for domain definition matching PaymentEngine.
    /// </summary>
    private class Domain
    {
        public string Name { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
        public int ChainId { get; set; }
        public string VerifyingContract { get; set; } = string.Empty;
    }

    /// <summary>
    /// Helper class for transfer message matching PaymentEngine.
    /// </summary>
    private class TransferMessage
    {
        public string From { get; set; } = string.Empty;
        public string To { get; set; } = string.Empty;
        public BigInteger Value { get; set; }
        public long ValidAfter { get; set; }
        public long ValidBefore { get; set; }
        public byte[] Nonce { get; set; } = Array.Empty<byte>();
    }
}
