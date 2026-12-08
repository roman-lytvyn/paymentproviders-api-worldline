using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class AddressPersonal
{
    /// <summary>Second line of street or additional address information</summary>
    [JsonProperty("additionalInfo")]
    public string? AdditionalInfo { get; set; }

    /// <summary>City</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>Company Name</summary>
    [JsonProperty("companyName")]
    public string? CompanyName { get; set; }

    /// <summary>ISO 3166-1 alpha-2 country code</summary>
    [JsonProperty("countryCode")]
    public string? CountryCode { get; set; }

    /// <summary>House number</summary>
    [JsonProperty("houseNumber")]
    public string? HouseNumber { get; set; }

    /// <summary>Object containing the name details of the customer</summary>
    [JsonProperty("name")]
    public PersonalName? Name { get; set; }

    /// <summary>ISO 3166-2 country subdivision code</summary>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>Street name</summary>
    [JsonProperty("street")]
    public string? Street { get; set; }

    /// <summary>Zip code</summary>
    [JsonProperty("zip")]
    public string? Zip { get; set; }
}
