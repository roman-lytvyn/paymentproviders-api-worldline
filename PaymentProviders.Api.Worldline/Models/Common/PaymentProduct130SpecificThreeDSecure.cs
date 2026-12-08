using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProduct130SpecificThreeDSecure
{
    /// <summary>Indicates the Acquirer TRA exemption</summary>
    [JsonProperty("acquirerExemption")]
    public bool? AcquirerExemption { get; set; }

    /// <summary>Score calculated by the 3DS Requestor and provided to CB Scoring service only.</summary>
    [JsonProperty("merchantScore")]
    public string? MerchantScore { get; set; }

    /// <summary>Number of purchased items or services. 99 if more than 99 items</summary>
    [JsonProperty("numberOfItems")]
    public long? NumberOfItems { get; set; }

    /// <summary>Indicates the type of payment for which an authentication is requested</summary>
    [JsonProperty("usecase")]
    public string? Usecase { get; set; }
}
