using Nethereum.ABI.EIP712;
using Nethereum.ABI.FunctionEncoding.Attributes;
using Nethereum.Signer;
using Nethereum.Signer.EIP712;
using System.Numerics;
using X402.Client.SDK.Models;

namespace X402.Client.SDK.Payment;

/// <summary>
/// Core payment engine for EIP-712 signature generation.
/// Provides cryptographic signing functionality for EIP-3009 payment authorizations.
/// </summary>
public static class PaymentEngine
{
    private const string TypedDataPrimaryType = "TransferWithAuthorization";
    private const string DomainName = "USD Coin"; // Standard USDC EIP-3009 domain name
    private const string DomainVersion = "2"; // USDC uses version "2"

    /// <summary>
    /// Signs an EIP-3009 transfer using EIP-712 typed data signing.
    /// </summary>
    /// <param name="transfer">The unsigned transfer data to sign.</param>
    /// <param name="privateKey">The private key to sign with (hex string with or without 0x prefix).</param>
    /// <param name="chainId">The chain ID where the payment will be verified (1 for Ethereum mainnet, etc.).</param>
    /// <returns>A complete signed payload with signature components (v, r, s).</returns>
    /// <exception cref="ArgumentNullException">Thrown when transfer or privateKey is null.</exception>
    /// <exception cref="ArgumentException">Thrown when chainId is invalid or privateKey is malformed.</exception>
    /// <exception cref="Exceptions.SigningException">Thrown when signing fails.</exception>
    public static Task<Eip3009Payload> SignPaymentAsync(
        Eip3009Transfer transfer,
        string privateKey,
        int chainId)
    {
        // Validate inputs
        if (transfer == null)
            throw new ArgumentNullException(nameof(transfer));

        if (string.IsNullOrWhiteSpace(privateKey))
            throw new ArgumentNullException(nameof(privateKey));

        if (chainId <= 0)
            throw new ArgumentException("Chain ID must be positive", nameof(chainId));

        // Validate transfer data
        var validation = transfer.Validate();
        if (!validation.IsValid)
            throw new ArgumentException($"Invalid transfer data: {validation.ErrorMessage}", nameof(transfer));

        try
        {
            // Normalize private key (remove 0x prefix if present)
            var normalizedKey = privateKey.StartsWith("0x")
                ? privateKey[2..]
                : privateKey;

            // Validate private key format
            if (normalizedKey.Length != 64 || !normalizedKey.All(c => char.IsAsciiHexDigit(c)))
                throw new ArgumentException("Private key must be a 64-character hex string", nameof(privateKey));

            // Create EIP-712 domain
            var domain = new Domain
            {
                Name = DomainName,
                Version = DomainVersion,
                ChainId = chainId,
                VerifyingContract = transfer.To // The token contract address
            };

            // Create typed data with manual types dictionary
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
                PrimaryType = TypedDataPrimaryType
            };

            // Convert transfer to typed data message
            var message = new TransferWithAuthorization
            {
                From = transfer.From,
                To = transfer.To,
                Value = BigInteger.Parse(transfer.Value),
                ValidAfter = transfer.ValidAfter,
                ValidBefore = transfer.ValidBefore,
                Nonce = ConvertNonceToBytes32(transfer.Nonce)
            };

            // Sign using EIP-712
            var signer = new Eip712TypedDataSigner();
            var signature = signer.SignTypedDataV4(message, typedData, new EthECKey(normalizedKey));

            // Parse signature components
            var signatureComponents = ParseSignature(signature);

            // Create complete payload
            // Note: Nethereum/BouncyCastle automatically produces low-s signatures (EIP-2 compliant)
            var payload = Eip3009Payload.FromTransferAndSignature(transfer, signatureComponents);

            return Task.FromResult(payload);
        }
        catch (ArgumentException)
        {
            throw; // Re-throw validation exceptions
        }
        catch (Exception ex)
        {
            throw new Exceptions.SigningException(
                "Failed to sign payment with EIP-712. Ensure the private key is valid and the transfer data is correct.",
                ex);
        }
    }

    /// <summary>
    /// Parses a raw signature into v, r, s components.
    /// </summary>
    private static Eip3009Signature ParseSignature(string signature)
    {
        // Remove 0x prefix if present
        var sig = signature.StartsWith("0x") ? signature[2..] : signature;

        if (sig.Length != 130) // 65 bytes * 2 hex chars
            throw new ArgumentException($"Invalid signature length: {sig.Length}, expected 130 hex characters");

        // Extract components (r: 32 bytes, s: 32 bytes, v: 1 byte)
        var r = "0x" + sig[..64];
        var s = "0x" + sig[64..128];
        var v = Convert.ToByte(sig[128..], 16);

        return new Eip3009Signature
        {
            V = v,
            R = r,
            S = s
        };
    }

    /// <summary>
    /// Converts a hex nonce string to a 32-byte array.
    /// </summary>
    private static byte[] ConvertNonceToBytes32(string nonce)
    {
        var normalized = nonce.StartsWith("0x") ? nonce[2..] : nonce;

        if (normalized.Length != 64)
            throw new ArgumentException("Nonce must be 32 bytes (64 hex characters)", nameof(nonce));

        return Convert.FromHexString(normalized);
    }

    /// <summary>
    /// EIP-712 domain for USDC EIP-3009 transfers.
    /// </summary>
    [Struct("EIP712Domain")]
    private class Domain
    {
        [Parameter("string", "name", 1)]
        public string Name { get; set; } = string.Empty;

        [Parameter("string", "version", 2)]
        public string Version { get; set; } = string.Empty;

        [Parameter("uint256", "chainId", 3)]
        public int ChainId { get; set; }

        [Parameter("address", "verifyingContract", 4)]
        public string VerifyingContract { get; set; } = string.Empty;
    }

    /// <summary>
    /// EIP-3009 TransferWithAuthorization message structure for EIP-712 signing.
    /// </summary>
    [Struct("TransferWithAuthorization")]
    private class TransferWithAuthorization
    {
        [Parameter("address", "from", 1)]
        public string From { get; set; } = string.Empty;

        [Parameter("address", "to", 2)]
        public string To { get; set; } = string.Empty;

        [Parameter("uint256", "value", 3)]
        public BigInteger Value { get; set; }

        [Parameter("uint256", "validAfter", 4)]
        public long ValidAfter { get; set; }

        [Parameter("uint256", "validBefore", 5)]
        public long ValidBefore { get; set; }

        [Parameter("bytes32", "nonce", 6)]
        public byte[] Nonce { get; set; } = Array.Empty<byte>();
    }
}
