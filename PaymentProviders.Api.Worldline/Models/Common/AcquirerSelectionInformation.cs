using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class AcquirerSelectionInformation
{
    /// <summary>Specifies whether a fallback occurred from the primary choice of the acquirer selection service.</summary>
    [JsonProperty("fallbackLevel")]
    public long? FallbackLevel { get; set; }

    /// <summary>Result of the acquirer selection operation</summary>
    [JsonProperty("result")]
    public string? Result { get; set; }

    /// <summary>Name of the rule used to select the acquirer</summary>
    [JsonProperty("ruleName")]
    public string? RuleName { get; set; }
}
