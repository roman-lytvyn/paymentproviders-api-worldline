using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CustomerDeviceOutput
{
    /// <summary>ISO 3166-1 alpha-2 country code</summary>
    [JsonProperty("ipAddressCountryCode")]
    public string? IpAddressCountryCode { get; set; }
}
