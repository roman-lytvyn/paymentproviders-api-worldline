using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class GetIINDetailsRequest
{
    /// <summary>The first digits of the credit card number from left to right with a minimum of 6 digits. Providing additional digits (up to 19) can result in more co-brands being returned.</summary>
    [JsonProperty("bin")]
    public string? Bin { get; set; }

    /// <summary>Optional payment context to refine the IIN lookup to filter out payment products not applicable to your payment.</summary>
    [JsonProperty("paymentContext")]
    public PaymentContext? PaymentContext { get; set; }
}
