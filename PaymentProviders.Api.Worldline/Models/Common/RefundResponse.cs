using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class RefundResponse
{
    /// <summary>This is our unique payment transaction identifier.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Object containing refund details</summary>
    [JsonProperty("refundOutput")]
    public RefundOutput? RefundOutput { get; set; }

    /// <summary>Current high-level status of the payment in a human-readable form.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("statusOutput")]
    public OrderStatusOutput? StatusOutput { get; set; }
}
