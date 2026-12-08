using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class SubmitBatchResponse
{
    /// <summary>Unique batch reference submitted by the merchant.</summary>
    [JsonProperty("merchantBatchReference")]
    public string? MerchantBatchReference { get; set; }

    /// <summary>The total number of batch items that were included in the submitted batch.</summary>
    [JsonProperty("totalCount")]
    public long? TotalCount { get; set; }
}
