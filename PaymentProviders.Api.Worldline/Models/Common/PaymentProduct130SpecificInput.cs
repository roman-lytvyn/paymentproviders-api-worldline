using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProduct130SpecificInput
{
    /// <summary>Object containing specific data regarding 3-D Secure</summary>
    [JsonProperty("threeDSecure")]
    public PaymentProduct130SpecificThreeDSecure? ThreeDSecure { get; set; }
}
