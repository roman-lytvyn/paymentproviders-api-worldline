using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProductSessionResponse
{
    /// <summary>The specific output details of the created payment product session for Apple Pay (payment product 302).</summary>
    [JsonProperty("paymentProductSession302SpecificOutput")]
    public PaymentProductSession302SpecificOutput? PaymentProductSession302SpecificOutput { get; set; }
}
