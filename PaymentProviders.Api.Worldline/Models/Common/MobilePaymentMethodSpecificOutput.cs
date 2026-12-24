using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class MobilePaymentMethodSpecificOutput
{
    /// <summary>Card Authorization code as returned by the acquirer</summary>
    [JsonProperty("authorisationCode")]
    public string? AuthorisationCode { get; set; }

    /// <summary>Fraud results contained in the CardFraudResults object</summary>
    [JsonProperty("fraudResults")]
    public CardFraudResults? FraudResults { get; set; }

    /// <summary>The card network that was used for a mobile payment method operation</summary>
    [JsonProperty("network")]
    public string? Network { get; set; }

    /// <summary>Object containing payment details</summary>
    [JsonProperty("paymentData")]
    public MobilePaymentData? PaymentData { get; set; }

    /// <summary>Payment product identifier - Please see Products documentation for a full overview of possible values.</summary>
    [JsonProperty("paymentProductId")]
    public long? PaymentProductId { get; set; }

    /// <summary>3D Secure results object</summary>
    [JsonProperty("threeDSecureResults")]
    public ThreeDSecureResults? ThreeDSecureResults { get; set; }
}
