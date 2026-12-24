using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CardPaymentMethodSpecificOutputSummaryCard
{
    /// <summary>The masked credit/debit card number</summary>
    [JsonProperty("cardNumber")]
    public string? CardNumber { get; set; }
}
