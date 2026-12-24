using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class AcquirerInformation
{
    /// <summary>Information about the acquirer selection</summary>
    [JsonProperty("acquirerSelectionInformation")]
    public AcquirerSelectionInformation? AcquirerSelectionInformation { get; set; }

    /// <summary>Name of the acquirer used to process the transaction</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }
}
