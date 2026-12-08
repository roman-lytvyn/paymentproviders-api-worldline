using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class SurchargeForPaymentLink
{
    /// <summary>The surcharge mode which defines how a merchant will apply surcharging. pass-through - Merchant to define and apply surcharge amount for a transaction for processing. This mode is not supported on Create Hosted Checkout Session. on-behalf-of - Merchant to instruct the payment platform to calculate and apply a surcharge amount to a transaction, based on the merchant’s surcharge configuration, net amount, and payment product type.</summary>
    [JsonProperty("surchargeMode")]
    public string? SurchargeMode { get; set; }
}
