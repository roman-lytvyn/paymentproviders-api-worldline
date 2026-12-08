using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class RefundPaymentBatchRequest
{
    /// <summary>This is our unique payment transaction identifier.</summary>
    [JsonProperty("paymentId")]
    public string? PaymentId { get; set; }

    [JsonProperty("refund")]
    public RefundRequest? Refund { get; set; }
}
