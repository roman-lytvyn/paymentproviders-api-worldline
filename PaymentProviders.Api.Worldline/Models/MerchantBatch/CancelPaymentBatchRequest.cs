using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CancelPaymentBatchRequest
{
    [JsonProperty("cancel")]
    public CancelPaymentRequest? Cancel { get; set; }

    /// <summary>This is our unique payment transaction identifier.</summary>
    [JsonProperty("paymentId")]
    public string? PaymentId { get; set; }
}
