using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProduct5002SpecificData
{
    /// <summary>Collection of parameters and their respective values to pass to the Click to Pay frontend SDK/API to intialize a payment.</summary>
    [JsonProperty("apiParameters")]
    public ApiParameters? ApiParameters { get; set; }
}
