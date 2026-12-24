using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class SubsequentPaymentBatchRequest
{
    /// <summary>This is our unique payment transaction identifier.</summary>
    [JsonProperty("paymentId")]
    public string? PaymentId { get; set; }

    [JsonProperty("subsequent")]
    public SubsequentPaymentRequest? Subsequent { get; set; }
}
