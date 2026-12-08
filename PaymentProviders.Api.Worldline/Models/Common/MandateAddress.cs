using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class MandateAddress
{
    /// <summary>City Required for Create mandate and Create payment calls. Required for Create hostedCheckout calls where the IBAN is also provided.</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>ISO 3166-1 alpha-2 country code. Required for Create mandate and Create payment calls. Required for Create hostedCheckout calls where the IBAN is also provided.</summary>
    [JsonProperty("countryCode")]
    public string? CountryCode { get; set; }

    /// <summary>House number</summary>
    [JsonProperty("houseNumber")]
    public string? HouseNumber { get; set; }

    /// <summary>Streetname. Required for Create mandate and Create payment calls. Required for Create hostedCheckout calls where the IBAN is also provided.</summary>
    [JsonProperty("street")]
    public string? Street { get; set; }

    /// <summary>Zip code. Required for Create mandate and Create payment calls. Required for Create hostedCheckout calls where the IBAN is also provided.</summary>
    [JsonProperty("zip")]
    public string? Zip { get; set; }
}
