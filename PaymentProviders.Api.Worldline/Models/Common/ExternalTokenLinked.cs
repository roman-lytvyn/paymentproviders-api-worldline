using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class ExternalTokenLinked
{
    [JsonProperty("computedToken")]
    public string? ComputedToken { get; set; }

    [JsonProperty("gTSComputedToken")]
    public string? GTSComputedToken { get; set; }

    [JsonProperty("generatedToken")]
    public string? GeneratedToken { get; set; }
}
