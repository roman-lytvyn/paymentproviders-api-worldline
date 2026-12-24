using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class ThreeDsInputData
{
    /// <summary>Merchant’s Acquirer ID.</summary>
    [JsonProperty("acquirerId")]
    public string? AcquirerId { get; set; }

    /// <summary>Acquirer’s Merchant ID.</summary>
    [JsonProperty("acquirerMid")]
    public string? AcquirerMid { get; set; }

    /// <summary>The ID assigned to the merchant for authentication request to initiate 3DS with MPI.</summary>
    [JsonProperty("requestorId")]
    public string? RequestorId { get; set; }
}
