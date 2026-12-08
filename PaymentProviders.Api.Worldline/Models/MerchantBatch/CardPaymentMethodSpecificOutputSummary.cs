using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CardPaymentMethodSpecificOutputSummary
{
    /// <summary>Card details</summary>
    [JsonProperty("card")]
    public CardPaymentMethodSpecificOutputSummaryCard? Card { get; set; }

    /// <summary>ID of the token. This property is populated when the payment was done with a token or when the payment was tokenized.</summary>
    [JsonProperty("token")]
    public string? Token { get; set; }
}
