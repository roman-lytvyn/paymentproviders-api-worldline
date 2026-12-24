using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class MobilePaymentMethodSpecificInput
{
    /// <summary>Determines the type of the authorization that will be used. Allowed values: FINAL_AUTHORIZATION - The payment creation results in an authorization that is ready for capture. Final authorizations can't be reversed and need to be captured for the full amount within 7 days. PRE_AUTHORIZATION - The payment creation results in a pre-authorization that is ready for capture. Pre-authortizations can be reversed and can be captured within 30 days. The capture amount can be lower than the authorized amount. SALE - The payment creation results in an authorization that is already captured at the moment of approval. Only used with some acquirers, ignored for acquirers that do not support this. In case the acquirer does not allow this to be specified the authorizationMode is 'unspecified', which behaves similar to a final authorization.</summary>
    [JsonProperty("authorizationMode")]
    public string? AuthorizationMode { get; set; }

    /// <summary>Container for all auto capture-related settings.</summary>
    [JsonProperty("autoCapture")]
    public AutoCapture? AutoCapture { get; set; }

    /// <summary>The payment data if you do the decryption of the encrypted payment data yourself.</summary>
    [JsonProperty("decryptedPaymentData")]
    public DecryptedPaymentData? DecryptedPaymentData { get; set; }

    /// <summary>The payment data if we will do the decryption of the encrypted payment data. Typically you'd use encryptedCustomerInput in the root of the create payment request to provide the encrypted payment data instead. For Apple Pay, the encrypted payment data can be found in property data of the PKPayment.token.paymentData property.</summary>
    [JsonProperty("encryptedPaymentData")]
    public string? EncryptedPaymentData { get; set; }

    /// <summary>Ephemeral Key A unique generated key used by Apple to encrypt data.</summary>
    [JsonProperty("ephemeralKey")]
    public string? EphemeralKey { get; set; }

    /// <summary>Object containing information specific to Apple Pay.</summary>
    [JsonProperty("paymentProduct302SpecificInput")]
    public MobilePaymentProduct302SpecificInput? PaymentProduct302SpecificInput { get; set; }

    /// <summary>Object containing information specific to Google Pay. Required for payments with product 320.</summary>
    [JsonProperty("paymentProduct320SpecificInput")]
    public MobilePaymentProduct320SpecificInput? PaymentProduct320SpecificInput { get; set; }

    /// <summary>Payment product identifier - Please see Products documentation for a full overview of possible values.</summary>
    [JsonProperty("paymentProductId")]
    public long? PaymentProductId { get; set; }

    /// <summary>Public Key Hash A unique identifier to retrieve key used by Apple to encrypt information.</summary>
    [JsonProperty("publicKeyHash")]
    public string? PublicKeyHash { get; set; }

    /// <summary>true = the payment requires approval before the funds will be captured using the Approve payment or Capture payment API false = the payment does not require approval, and the funds will be captured automatically</summary>
    [JsonProperty("requiresApproval")]
    public bool? RequiresApproval { get; set; }
}
