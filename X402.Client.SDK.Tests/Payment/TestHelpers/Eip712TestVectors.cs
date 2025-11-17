using X402.Client.SDK.Models;

namespace X402.Client.SDK.Tests.Payment.TestHelpers;

/// <summary>
/// Test vectors and known test data for EIP-712 signing tests.
/// Contains private keys, addresses, and test transfers for consistent testing.
/// </summary>
public static class Eip712TestVectors
{
    /// <summary>
    /// Test private key (DO NOT use in production).
    /// This is a well-known test private key from Ethereum test suites.
    /// </summary>
    public const string TestPrivateKey = "4c0883a69102937d6231471b5dbb6204fe512961708279f8c3a4e3e3b3c8a5db";

    /// <summary>
    /// Test private key with 0x prefix.
    /// </summary>
    public const string TestPrivateKeyWithPrefix = "0x4c0883a69102937d6231471b5dbb6204fe512961708279f8c3a4e3e3b3c8a5db";

    /// <summary>
    /// Ethereum address corresponding to TestPrivateKey.
    /// Derived from private key: 4c0883a69102937d6231471b5dbb6204fe512961708279f8c3a4e3e3b3c8a5db
    /// </summary>
    public const string TestAddress = "0x480182c50f3d700AaD273059ec9c7e9045093e52";

    /// <summary>
    /// Alternative test private key for testing different signers.
    /// </summary>
    public const string AlternativePrivateKey = "4646464646464646464646464646464646464646464646464646464646464646";

    /// <summary>
    /// Ethereum address corresponding to AlternativePrivateKey.
    /// </summary>
    public const string AlternativeAddress = "0x9d8A62f656a8d1615C1294fd71e9CFb3E4855A4F";

    /// <summary>
    /// USDC contract address on Ethereum mainnet.
    /// </summary>
    public const string UsdcContractAddress = "0xA0b86991c6218b36c1d19D4a2e9Eb0cE3606eB48";

    /// <summary>
    /// Test recipient address.
    /// </summary>
    public const string TestRecipient = "0x1234567890123456789012345678901234567890";

    /// <summary>
    /// Standard test nonce (32 bytes).
    /// </summary>
    public const string TestNonce = "0x0000000000000000000000000000000000000000000000000000000000000001";

    /// <summary>
    /// Creates a standard test transfer with default values.
    /// </summary>
    /// <param name="from">From address (defaults to TestAddress).</param>
    /// <param name="to">To address (defaults to UsdcContractAddress).</param>
    /// <param name="value">Transfer amount (defaults to 1 USDC = 1000000).</param>
    /// <param name="validAfter">Valid after timestamp (defaults to 0).</param>
    /// <param name="validBefore">Valid before timestamp (defaults to far future).</param>
    /// <param name="nonce">Nonce (defaults to TestNonce).</param>
    /// <returns>A valid Eip3009Transfer for testing.</returns>
    public static Eip3009Transfer CreateTestTransfer(
        string? from = null,
        string? to = null,
        string? value = null,
        long? validAfter = null,
        long? validBefore = null,
        string? nonce = null)
    {
        return new Eip3009Transfer
        {
            From = from ?? TestAddress,
            To = to ?? UsdcContractAddress,
            Value = value ?? "1000000", // 1 USDC (6 decimals)
            ValidAfter = validAfter ?? 0,
            ValidBefore = validBefore ?? DateTimeOffset.UtcNow.AddDays(7).ToUnixTimeSeconds(),
            Nonce = nonce ?? TestNonce
        };
    }

    /// <summary>
    /// Creates a test transfer with a unique nonce.
    /// </summary>
    /// <returns>A valid Eip3009Transfer with random nonce.</returns>
    public static Eip3009Transfer CreateTestTransferWithUniqueNonce()
    {
        var nonceBytes = Guid.NewGuid().ToByteArray();
        var additionalBytes = Guid.NewGuid().ToByteArray();
        var combined = nonceBytes.Concat(additionalBytes).Take(32).ToArray();
        var nonce = "0x" + Convert.ToHexString(combined).ToLower();

        return CreateTestTransfer(nonce: nonce);
    }

    /// <summary>
    /// Standard test chain IDs for various networks.
    /// </summary>
    public static class ChainIds
    {
        public const int Ethereum = 1;
        public const int Sepolia = 11155111;
        public const int Base = 8453;
        public const int BaseSepolia = 84532;
        public const int Polygon = 137;
        public const int PolygonAmoy = 80002;
    }
}
