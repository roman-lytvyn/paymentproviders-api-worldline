using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class GetBatchStatusResponse
{
    /// <summary>The total number of items included in the batch submission.</summary>
    [JsonProperty("itemCount")]
    public long? ItemCount { get; set; }

    /// <summary>Unique batch reference submitted by the merchant.</summary>
    [JsonProperty("merchantBatchReference")]
    public string? MerchantBatchReference { get; set; }

    /// <summary>The specific operation type being requested for the batch.</summary>
    [JsonProperty("operationType")]
    public string? OperationType { get; set; }

    /// <summary>The status of the batch.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
