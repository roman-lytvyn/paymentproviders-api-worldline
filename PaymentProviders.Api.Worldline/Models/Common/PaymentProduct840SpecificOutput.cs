using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProduct840SpecificOutput
{
    /// <summary>Deprecated - Use billingPersonalAddress instead</summary>
    [JsonProperty("billingAddress")]
    public Address? BillingAddress { get; set; }

    /// <summary>Object containing address information</summary>
    [JsonProperty("billingPersonalAddress")]
    public AddressPersonal? BillingPersonalAddress { get; set; }

    /// <summary>Object containing the details of the PayPal account</summary>
    [JsonProperty("customerAccount")]
    public PaymentProduct840CustomerAccount? CustomerAccount { get; set; }

    /// <summary>Deprecated - Use shippingAddress instead</summary>
    [JsonProperty("customerAddress")]
    public Address? CustomerAddress { get; set; }

    /// <summary>Id of a transaction given by PayPal</summary>
    [JsonProperty("payPalTransactionId")]
    public string? PayPalTransactionId { get; set; }

    /// <summary>Kind of seller protection in force for the PayPal transaction</summary>
    [JsonProperty("protectionEligibility")]
    public ProtectionEligibility? ProtectionEligibility { get; set; }

    /// <summary>Object containing address information</summary>
    [JsonProperty("shippingAddress")]
    public AddressPersonal? ShippingAddress { get; set; }
}
