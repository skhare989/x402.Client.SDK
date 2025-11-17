using X402.Client.SDK.Models.Constants;

namespace X402.Client.SDK.Models.Extensions;

/// <summary>
/// Extension methods for PaymentRequirement operations.
/// Provides utilities for amount conversions, expiry checks, and network information.
/// </summary>
public static class PaymentRequirementExtensions
{
    // Extension block for PaymentRequirement
    extension(PaymentRequirement requirement)
    {
        /// <summary>
        /// Gets the amount in smallest unit for the payment requirement.
        /// Converts MaxAmountRequired (human-readable) to smallest unit based on token decimals.
        /// Example: "0.0001" USDC (6 decimals) → "100"
        /// </summary>
        /// <returns>Amount in smallest unit as string.</returns>
        public string GetSmallestUnitAmount() =>
            requirement.MaxAmountRequired.ToSmallestUnit(requirement.Metadata.TokenDecimals);

        /// <summary>
        /// Gets the formatted amount with token symbol for display.
        /// Example: "0.0001 USDC"
        /// </summary>
        /// <returns>Formatted amount string.</returns>
        public string GetFormattedAmount() =>
            requirement.MaxAmountRequired.WithSymbol(requirement.Metadata.TokenSymbol);

        /// <summary>
        /// Checks if the payment requirement has expired.
        /// </summary>
        /// <returns>True if expired, false otherwise.</returns>
        public bool IsExpired()
        {
            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            return requirement.ValidBefore < now;
        }

        /// <summary>
        /// Gets the time remaining until the requirement expires.
        /// </summary>
        /// <returns>Time remaining, or TimeSpan.Zero if expired.</returns>
        public TimeSpan TimeUntilExpiry()
        {
            var expiryTime = DateTimeOffset.FromUnixTimeSeconds(requirement.ValidBefore);
            var remaining = expiryTime - DateTimeOffset.UtcNow;

            return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
        }

        /// <summary>
        /// Gets the expiry time as a DateTimeOffset.
        /// </summary>
        /// <returns>Expiry time.</returns>
        public DateTimeOffset GetExpiryTime() =>
            DateTimeOffset.FromUnixTimeSeconds(requirement.ValidBefore);

        /// <summary>
        /// Gets the chain ID for the payment requirement's network.
        /// </summary>
        /// <returns>Chain ID, or null if network is not recognized.</returns>
        public int? GetChainId() =>
            NetworkConstants.GetChainId(requirement.Network);

        /// <summary>
        /// Checks if the requirement is for a testnet.
        /// </summary>
        /// <returns>True if network is a testnet, false otherwise.</returns>
        public bool IsTestnet() =>
            NetworkConstants.IsTestnet(requirement.Network);

        /// <summary>
        /// Checks if the requirement is for a mainnet.
        /// </summary>
        /// <returns>True if network is a mainnet, false otherwise.</returns>
        public bool IsMainnet() =>
            NetworkConstants.IsMainnet(requirement.Network);

        /// <summary>
        /// Gets the native currency symbol for the requirement's network.
        /// </summary>
        /// <returns>Native currency symbol (e.g., "ETH", "MATIC"), or null if not found.</returns>
        public string? GetNativeCurrency() =>
            NetworkConstants.NativeCurrencies.TryGetValue(requirement.Network, out var currency) ? currency : null;

        /// <summary>
        /// Creates a TokenOption from a PaymentRequirement.
        /// Useful for token selection when multiple payment options are available.
        /// </summary>
        /// <param name="userBalance">Optional user balance in this token (defaults to 0).</param>
        /// <returns>A TokenOption representing this payment requirement.</returns>
        public TokenOption ToTokenOption(decimal userBalance = 0) => new()
        {
            Network = requirement.Network,
            AssetContract = requirement.AssetContract,
            Symbol = requirement.Metadata.TokenSymbol,
            TokenName = requirement.Metadata.TokenName,
            TokenDecimals = requirement.Metadata.TokenDecimals,
            Recipient = requirement.Recipient,
            Balance = userBalance
        };

        /// <summary>
        /// Checks if the user has sufficient balance to pay this requirement.
        /// </summary>
        /// <param name="userBalance">User's balance in the payment token (human-readable format).</param>
        /// <returns>True if user has sufficient balance, false otherwise.</returns>
        public bool HasSufficientBalance(decimal userBalance)
        {
            if (!decimal.TryParse(requirement.MaxAmountRequired, out var requiredAmount))
                return false;

            return userBalance >= requiredAmount;
        }

        /// <summary>
        /// Gets a human-readable description of the payment requirement.
        /// Includes amount, token, and description.
        /// </summary>
        /// <returns>Formatted description string.</returns>
        public string GetDisplayDescription() =>
            $"Pay {requirement.GetFormattedAmount()} for {requirement.Description}";

        /// <summary>
        /// Checks if the payment scheme is supported.
        /// </summary>
        /// <returns>True if scheme is supported, false otherwise.</returns>
        public bool IsSupportedScheme() =>
            ValidationConstants.IsSupportedScheme(requirement.Scheme);

        /// <summary>
        /// Gets the network type (mainnet or testnet) as a string.
        /// </summary>
        /// <returns>"Mainnet", "Testnet", or "Unknown".</returns>
        public string GetNetworkType()
        {
            if (requirement.IsMainnet()) return "Mainnet";
            if (requirement.IsTestnet()) return "Testnet";
            return "Unknown";
        }
    }
}
