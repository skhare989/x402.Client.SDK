using System.Text;
using Nethereum.Util;
using X402.Client.SDK.Models.Constants;

namespace X402.Client.SDK.Models.Extensions;

/// <summary>
/// Extension methods for Ethereum address validation and normalization.
/// Provides EIP-55 checksum validation and address formatting utilities.
/// </summary>
public static class AddressExtensions
{
    // Extension block for Ethereum addresses
    extension(string address)
    {
        /// <summary>
        /// Validates an Ethereum address format (basic validation).
        /// Checks if the address is 42 characters (0x + 40 hex chars) and properly formatted.
        /// </summary>
        /// <returns>True if the address format is valid, false otherwise.</returns>
        public bool IsValidEthereumAddress() =>
            ValidationConstants.IsValidEthereumAddress(address);

        /// <summary>
        /// Normalizes an Ethereum address to lowercase with 0x prefix.
        /// Example: "0xABC..." → "0xabc..."
        /// </summary>
        /// <returns>Normalized lowercase address.</returns>
        /// <exception cref="ArgumentException">Thrown if address format is invalid.</exception>
        public string ToLowercase()
        {
            if (!address.IsValidEthereumAddress())
                throw new ArgumentException("Invalid Ethereum address format");

            return address.ToLowerInvariant();
        }

        /// <summary>
        /// Converts an Ethereum address to EIP-55 checksum format.
        /// Uses Keccak-256 hashing to create a mixed-case address for error detection.
        /// </summary>
        /// <returns>EIP-55 checksum address.</returns>
        /// <exception cref="ArgumentException">Thrown if address format is invalid.</exception>
        public string ToChecksumAddress()
        {
            if (!address.IsValidEthereumAddress())
                throw new ArgumentException("Invalid Ethereum address format");

            // Remove 0x prefix and convert to lowercase
            var addressLower = address[2..].ToLowerInvariant();

        // Compute Keccak-256 hash of the lowercase address
        var hash = ComputeKeccak256Hash(addressLower);

        // Build checksum address
        var checksumAddress = new StringBuilder("0x");
        for (int i = 0; i < addressLower.Length; i++)
        {
            // If the corresponding hash character is >= 8, capitalize the address character
            var hashChar = hash[i];
            var addressChar = addressLower[i];

            if (char.IsLetter(addressChar))
            {
                var hashValue = hashChar >= '0' && hashChar <= '9'
                    ? hashChar - '0'
                    : hashChar - 'a' + 10;

                checksumAddress.Append(hashValue >= 8 ? char.ToUpperInvariant(addressChar) : addressChar);
            }
            else
            {
                checksumAddress.Append(addressChar);
            }
        }

        return checksumAddress.ToString();
    }

        /// <summary>
        /// Validates if an address has correct EIP-55 checksum.
        /// </summary>
        /// <returns>True if the checksum is valid or address is all lowercase/uppercase, false otherwise.</returns>
        public bool HasValidChecksum()
        {
            if (!address.IsValidEthereumAddress())
                return false;

            // Addresses that are all lowercase or all uppercase don't have checksum
            var addressPart = address[2..];
            if (addressPart == addressPart.ToLowerInvariant() || addressPart == addressPart.ToUpperInvariant())
                return true;

            // Compare with computed checksum address
            return address == address.ToChecksumAddress();
        }

        /// <summary>
        /// Compares two Ethereum addresses for equality (case-insensitive).
        /// </summary>
        /// <param name="otherAddress">Address to compare with.</param>
        /// <returns>True if addresses are equal, false otherwise.</returns>
        public bool EqualsAddress(string? otherAddress)
        {
            if (otherAddress == null)
                return false;

            if (!address.IsValidEthereumAddress() || !otherAddress.IsValidEthereumAddress())
                return false;

            return address.ToLowerInvariant() == otherAddress.ToLowerInvariant();
        }

        /// <summary>
        /// Truncates an address for display purposes.
        /// Example: "0x742d35Cc6634C0532925a3b844Bc9e7595f0bEb7" → "0x742d...bEb7"
        /// </summary>
        /// <param name="startChars">Number of characters to show at start (after 0x). Default is 4.</param>
        /// <param name="endChars">Number of characters to show at end. Default is 4.</param>
        /// <returns>Truncated address.</returns>
        public string Truncate(int startChars = 4, int endChars = 4)
        {
            if (!address.IsValidEthereumAddress())
                throw new ArgumentException("Invalid Ethereum address format");

            if (startChars + endChars >= 40)
                return address;

            var start = address[..(2 + startChars)];
            var end = address[^endChars..];

            return $"{start}...{end}";
        }
    }

    /// <summary>
    /// Computes Keccak-256 hash of a string (hex output).
    /// Used for EIP-55 checksum calculation.
    /// </summary>
    private static string ComputeKeccak256Hash(string input)
    {
        var inputBytes = Encoding.UTF8.GetBytes(input);
        var keccak = new Sha3Keccack();
        var hashBytes = keccak.CalculateHash(inputBytes);
        return Convert.ToHexString(hashBytes).ToLowerInvariant();
    }
}
