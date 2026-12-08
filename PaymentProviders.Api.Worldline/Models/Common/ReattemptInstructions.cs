using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class ReattemptInstructions
{
    /// <summary>Additional conditions to be met for reattempt. If the data is not provided by the acquirer, these fields are omitted from the response.</summary>
    [JsonProperty("conditions")]
    public ReattemptInstructionsConditions? Conditions { get; set; }

    /// <summary>Hours to wait before next reattempt.</summary>
    [JsonProperty("frozenPeriod")]
    public long? FrozenPeriod { get; set; }

    /// <summary>High-level use case. frozenPeriod and conditions , when provided, only apply if indicator is one of: retryLater : retry with no change; updateBeforeRetry : retry requires data updates; Otherwise: neverRetry : the current payment authorization cannot be retried; dontStorePanCredentials : no retry and no subsequent payment attempt or payment series using this PAN from credentials on file;</summary>
    [JsonProperty("indicator")]
    public string? Indicator { get; set; }
}
