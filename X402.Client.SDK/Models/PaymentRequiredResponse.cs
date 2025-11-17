using System.Text.Json.Serialization;

namespace X402.Client.SDK.Models;

/// <summary>
/// Response body for HTTP 402 Payment Required.
/// Contains one or more payment options that can be used to fulfill the payment requirement.
/// Maps to the Go struct: PaymentRequiredResponse
/// </summary>
public record PaymentRequiredResponse
{
    /// <summary>
    /// Error message (typically "payment required").
    /// Indicates why the request was rejected.
    /// </summary>
    [JsonPropertyName("error")]
    public required string Error { get; init; }

    /// <summary>
    /// List of payment options.
    /// Usually contains one option, but may include multiple tokens/networks the API accepts.
    /// The client can choose which payment option to use.
    /// </summary>
    [JsonPropertyName("paymentRequirements")]
    public required List<PaymentRequirement> PaymentRequirements { get; init; }

    /// <summary>
    /// Validates the payment required response.
    /// </summary>
    /// <returns>ValidationResult indicating whether the response is valid.</returns>
    public ValidationResult Validate()
    {
        if (string.IsNullOrWhiteSpace(Error))
            return ValidationResult.Error("Error message cannot be empty");

        if (PaymentRequirements == null || PaymentRequirements.Count == 0)
            return ValidationResult.Error("PaymentRequirements cannot be empty");

        foreach (var requirement in PaymentRequirements)
        {
            var validation = requirement.Validate();
            if (!validation.IsValid)
                return validation;
        }

        return ValidationResult.Success;
    }
}
