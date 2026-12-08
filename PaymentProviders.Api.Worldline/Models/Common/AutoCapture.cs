using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class AutoCapture
{
    /// <summary>Delay in minutes between authorization and automatic capture for this request. Minimum value is 0 minutes, maximum value is 43200 minutes (30 days).</summary>
    [JsonProperty("delayInMinutes")]
    public long? DelayInMinutes { get; set; }
}
