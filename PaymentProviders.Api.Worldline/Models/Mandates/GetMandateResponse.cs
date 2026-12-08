using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class GetMandateResponse
{
    /// <summary>Object containing the created mandate.</summary>
    [JsonProperty("mandate")]
    public MandateResponse? Mandate { get; set; }
}
