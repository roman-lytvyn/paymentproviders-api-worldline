using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class SurchargeCalculationCard
{
    /// <summary>The complete credit/debit card number (also known as the PAN) is always obfuscated in any of our responses.</summary>
    [JsonProperty("cardNumber")]
    public string? CardNumber { get; set; }

    /// <summary>Payment product identifier - Please see Products documentation for a full overview of possible values.</summary>
    [JsonProperty("paymentProductId")]
    public long? PaymentProductId { get; set; }
}
