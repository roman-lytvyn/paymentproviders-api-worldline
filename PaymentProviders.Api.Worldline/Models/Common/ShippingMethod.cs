using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class ShippingMethod
{
    /// <summary>Details about the shipping method</summary>
    [JsonProperty("details")]
    public string? Details { get; set; }

    /// <summary>Name of the shipping method</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Number of hours to delivery</summary>
    [JsonProperty("speed")]
    public long? Speed { get; set; }

    /// <summary>Shipping method type</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
