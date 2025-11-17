using System.Numerics;

namespace X402.Client.SDK.Models.Extensions;

/// <summary>
/// Extension methods for amount conversions between human-readable and smallest unit formats.
/// Handles decimal precision correctly for ERC-20 tokens with varying decimal places.
/// </summary>
public static class AmountExtensions
{
    // Extension block for string-based amounts
    extension(string amount)
    {
        /// <summary>
        /// Converts a human-readable amount to smallest unit value.
        /// Example: "0.0001" USDC (6 decimals) → "100"
        /// </summary>
        /// <param name="decimals">Number of decimal places for the token.</param>
        /// <returns>Amount in smallest unit as string.</returns>
        /// <exception cref="ArgumentException">Thrown if amount is invalid or decimals is out of range.</exception>
        public string ToSmallestUnit(int decimals)
        {
            if (!decimal.TryParse(amount, out var decimalAmount) || decimalAmount <= 0)
                throw new ArgumentException("Amount must be a positive decimal number");

            if (decimals < 0 || decimals > 18)
                throw new ArgumentException("Decimals must be between 0 and 18", nameof(decimals));

            // Multiply by 10^decimals to get smallest unit
            var multiplier = BigInteger.Pow(10, decimals);
            var smallestUnit = decimalAmount * (decimal)multiplier;

            // Round to nearest integer (no fractional smallest units)
            return ((BigInteger)Math.Round(smallestUnit)).ToString();
        }

        /// <summary>
        /// Converts a smallest unit value to human-readable amount.
        /// Example: "100" USDC (6 decimals) → "0.0001"
        /// </summary>
        /// <param name="decimals">Number of decimal places for the token.</param>
        /// <returns>Human-readable decimal amount as string.</returns>
        /// <exception cref="ArgumentException">Thrown if smallestUnit is invalid or decimals is out of range.</exception>
        public string ToHumanReadable(int decimals)
        {
            if (!BigInteger.TryParse(amount, out var value) || value < 0)
                throw new ArgumentException("SmallestUnit must be a non-negative integer");

            if (decimals < 0 || decimals > 18)
                throw new ArgumentException("Decimals must be between 0 and 18", nameof(decimals));

            // Divide by 10^decimals to get human-readable amount
            var divisor = BigInteger.Pow(10, decimals);
            var humanReadable = (decimal)value / (decimal)divisor;

            return humanReadable.ToString($"F{decimals}").TrimEnd('0').TrimEnd('.');
        }

        /// <summary>
        /// Formats an amount with token symbol for display.
        /// Example: "0.0001" with "USDC" → "0.0001 USDC"
        /// </summary>
        /// <param name="symbol">Token symbol (e.g., "USDC").</param>
        /// <returns>Formatted amount with symbol.</returns>
        public string WithSymbol(string symbol) => $"{amount} {symbol}";

        /// <summary>
        /// Checks if an amount string is valid.
        /// </summary>
        /// <returns>True if amount is a valid positive decimal, false otherwise.</returns>
        public bool IsValidAmount() =>
            !string.IsNullOrWhiteSpace(amount) &&
            decimal.TryParse(amount, out var value) &&
            value > 0;

        /// <summary>
        /// Checks if a smallest unit value is valid.
        /// </summary>
        /// <returns>True if value is a valid non-negative integer, false otherwise.</returns>
        public bool IsValidSmallestUnit() =>
            !string.IsNullOrWhiteSpace(amount) &&
            BigInteger.TryParse(amount, out var value) &&
            value >= 0;
    }

    // Extension block for decimal amounts
    extension(decimal amount)
    {
        /// <summary>
        /// Converts a decimal amount to smallest unit value.
        /// Example: 0.0001m USDC (6 decimals) → "100"
        /// </summary>
        /// <param name="decimals">Number of decimal places for the token.</param>
        /// <returns>Amount in smallest unit as string.</returns>
        /// <exception cref="ArgumentException">Thrown if amount is negative or decimals is out of range.</exception>
        public string ToSmallestUnit(int decimals)
        {
            if (amount < 0)
                throw new ArgumentException("Amount cannot be negative");

            if (decimals < 0 || decimals > 18)
                throw new ArgumentException("Decimals must be between 0 and 18", nameof(decimals));

            var multiplier = BigInteger.Pow(10, decimals);
            var smallestUnit = amount * (decimal)multiplier;

            return ((BigInteger)Math.Round(smallestUnit)).ToString();
        }
    }
}
