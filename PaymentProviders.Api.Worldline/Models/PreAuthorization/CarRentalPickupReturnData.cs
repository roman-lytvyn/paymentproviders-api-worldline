using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CarRentalPickupReturnData
{
    /// <summary>Address of the pickup/return location</summary>
    [JsonProperty("address")]
    public string? Address { get; set; }

    /// <summary>City of the pickup/return location</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>Country of the pickup/return location ISO 3166-1 numeric</summary>
    [JsonProperty("country")]
    public long? Country { get; set; }

    /// <summary>UTC Time at which the vehicle was rented/picked up or returned.</summary>
    [JsonProperty("date")]
    public string? Date { get; set; }

    /// <summary>This field contains data that uniquely identifies the location where the car was picked up or returned (e.g., DBA name, hotel, airport, etc.).</summary>
    [JsonProperty("location")]
    public string? Location { get; set; }

    /// <summary>Postal code of the pickup/return location</summary>
    [JsonProperty("postcode")]
    public string? Postcode { get; set; }

    /// <summary>State/region of the pickup/return location</summary>
    [JsonProperty("state")]
    public string? State { get; set; }
}
