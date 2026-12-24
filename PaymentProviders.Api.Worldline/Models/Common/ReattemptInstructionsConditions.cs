using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class ReattemptInstructionsConditions
{
    /// <summary>Max number of reattempts permitted.</summary>
    [JsonProperty("maxAttempts")]
    public long? MaxAttempts { get; set; }

    /// <summary>Max hours during which reattempt can be made.</summary>
    [JsonProperty("maxDelay")]
    public long? MaxDelay { get; set; }
}
