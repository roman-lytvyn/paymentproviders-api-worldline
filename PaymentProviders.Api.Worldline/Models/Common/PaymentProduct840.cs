using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProduct840
{
    /// <summary>Contains an identifier supplied by PayPal which must be provided to the PayPal JavaScript SDK.</summary>
    [JsonProperty("orderId")]
    public string? OrderId { get; set; }
}
