using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CapturePaymentBatchRequest
{
    [JsonProperty("capture")]
    public CapturePaymentRequest? Capture { get; set; }

    /// <summary>This is our unique payment transaction identifier.</summary>
    [JsonProperty("paymentId")]
    public string? PaymentId { get; set; }
}
