using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class MandateAddressResponse
{
    /// <summary>City</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>ISO 3166-1 alpha-2 country code.</summary>
    [JsonProperty("countryCode")]
    public string? CountryCode { get; set; }

    /// <summary>House number</summary>
    [JsonProperty("houseNumber")]
    public string? HouseNumber { get; set; }

    /// <summary>Streetname</summary>
    [JsonProperty("street")]
    public string? Street { get; set; }

    /// <summary>Zip code</summary>
    [JsonProperty("zip")]
    public string? Zip { get; set; }
}
