using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProduct5407AutoCapture
{
    /// <summary>Delay in minutes between authorization and automatic capture for this request. Minimum value is 0 minutes, maximum value is 10,080 minutes (7 days).</summary>
    [JsonProperty("delayInMinutes")]
    public long? DelayInMinutes { get; set; }
}
