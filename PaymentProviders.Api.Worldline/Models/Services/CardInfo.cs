using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CardInfo
{
    /// <summary>Provide the complete credit/debit card number (also known as the PAN) for the most accurate results.</summary>
    [JsonProperty("cardNumber")]
    public string? CardNumber { get; set; }

    /// <summary>Payment product identifier - Please see Products documentation for a full overview of possible values.</summary>
    [JsonProperty("paymentProductId")]
    public long? PaymentProductId { get; set; }
}
