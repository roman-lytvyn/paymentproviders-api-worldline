using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProductSessionRequest
{
    /// <summary>The specific input details needed to create a payment product session for Apple Pay (payment product 302).</summary>
    [JsonProperty("paymentProductSession302SpecificInput")]
    public PaymentProductSession302SpecificInput? PaymentProductSession302SpecificInput { get; set; }
}
