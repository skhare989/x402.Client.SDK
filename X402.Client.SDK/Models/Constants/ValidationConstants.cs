using System.Text.RegularExpressions;

namespace X402.Client.SDK.Models.Constants;

/// <summary>
/// Constants used for validation throughout the SDK.
/// Provides regex patterns, limits, and other validation rules.
/// </summary>
public static partial class ValidationConstants
{
    /// <summary>
    /// Length of an Ethereum address (including 0x prefix).
    /// </summary>
    public const int EthereumAddressLength = 42;

    /// <summary>
    /// Length of a 32-byte hex string (including 0x prefix).
    /// Used for nonces, transaction hashes, and signature components.
    /// </summary>
    public const int Hex32ByteLength = 66;

    /// <summary>
    /// Minimum allowed token decimals.
    /// </summary>
    public const int MinTokenDecimals = 0;

    /// <summary>
    /// Maximum allowed token decimals (most ERC-20 tokens use 18 decimals).
    /// </summary>
    public const int MaxTokenDecimals = 18;

    /// <summary>
    /// Current supported x402 protocol version.
    /// </summary>
    public const int SupportedX402Version = 1;

    /// <summary>
    /// Maximum session cache lifetime in minutes (5 minutes default).
    /// Sessions are invalidated after this time for security.
    /// </summary>
    public const int MaxSessionLifetimeMinutes = 5;

    /// <summary>
    /// Valid values for EIP-712 signature V component.
    /// </summary>
    public static readonly HashSet<byte> ValidSignatureV = [27, 28];

    /// <summary>
    /// Supported payment schemes.
    /// </summary>
    public static readonly HashSet<string> SupportedSchemes = ["eip3009"];

    /// <summary>
    /// Valid payment status values.
    /// </summary>
    public static readonly HashSet<string> ValidPaymentStatuses =
    [
        "pending",
        "settled",
        "failed",
        "expired"
    ];

    /// <summary>
    /// Regex pattern for validating Ethereum addresses.
    /// Format: 0x followed by 40 hexadecimal characters.
    /// </summary>
    [GeneratedRegex("^0x[0-9a-fA-F]{40}$")]
    public static partial Regex EthereumAddressPattern();

    /// <summary>
    /// Regex pattern for validating hex strings (with 0x prefix).
    /// </summary>
    [GeneratedRegex("^0x[0-9a-fA-F]+$")]
    public static partial Regex HexStringPattern();

    /// <summary>
    /// Regex pattern for validating positive decimal numbers.
    /// </summary>
    [GeneratedRegex(@"^\d+(\.\d+)?$")]
    public static partial Regex DecimalNumberPattern();

    /// <summary>
    /// Regex pattern for validating positive integers (as strings).
    /// </summary>
    [GeneratedRegex(@"^\d+$")]
    public static partial Regex PositiveIntegerPattern();

    /// <summary>
    /// Validates an Ethereum address format.
    /// </summary>
    /// <param name="address">The address to validate.</param>
    /// <returns>True if the address is valid, false otherwise.</returns>
    public static bool IsValidEthereumAddress(string? address) =>
        !string.IsNullOrWhiteSpace(address) && EthereumAddressPattern().IsMatch(address);

    /// <summary>
    /// Validates a 32-byte hex string format.
    /// </summary>
    /// <param name="hexString">The hex string to validate.</param>
    /// <returns>True if the hex string is valid, false otherwise.</returns>
    public static bool IsValid32ByteHex(string? hexString) =>
        !string.IsNullOrWhiteSpace(hexString) &&
        hexString.StartsWith("0x") &&
        hexString.Length == Hex32ByteLength &&
        HexStringPattern().IsMatch(hexString);

    /// <summary>
    /// Validates a decimal number string.
    /// </summary>
    /// <param name="value">The value to validate.</param>
    /// <returns>True if the value is a valid positive decimal, false otherwise.</returns>
    public static bool IsValidDecimalAmount(string? value) =>
        !string.IsNullOrWhiteSpace(value) &&
        DecimalNumberPattern().IsMatch(value) &&
        decimal.TryParse(value, out var amount) &&
        amount > 0;

    /// <summary>
    /// Validates a positive integer string.
    /// </summary>
    /// <param name="value">The value to validate.</param>
    /// <returns>True if the value is a valid positive integer, false otherwise.</returns>
    public static bool IsValidPositiveInteger(string? value) =>
        !string.IsNullOrWhiteSpace(value) &&
        PositiveIntegerPattern().IsMatch(value) &&
        System.Numerics.BigInteger.TryParse(value, out var amount) &&
        amount > 0;

    /// <summary>
    /// Checks if a timestamp is expired.
    /// </summary>
    /// <param name="unixTimestamp">Unix timestamp in seconds.</param>
    /// <returns>True if the timestamp is in the past, false otherwise.</returns>
    public static bool IsExpired(long unixTimestamp) =>
        unixTimestamp < DateTimeOffset.UtcNow.ToUnixTimeSeconds();

    /// <summary>
    /// Checks if a scheme is supported.
    /// </summary>
    /// <param name="scheme">The payment scheme.</param>
    /// <returns>True if the scheme is supported, false otherwise.</returns>
    public static bool IsSupportedScheme(string? scheme) =>
        !string.IsNullOrWhiteSpace(scheme) && SupportedSchemes.Contains(scheme.ToLowerInvariant());
}
