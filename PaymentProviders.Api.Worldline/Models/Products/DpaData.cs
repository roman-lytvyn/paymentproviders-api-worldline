using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class DpaData
{
    /// <summary>Legal name of registered DPA.</summary>
    [JsonProperty("dpaName")]
    public string? DpaName { get; set; }
}
