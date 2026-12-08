using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class AirlinePassenger
{
    /// <summary>Airline loyalty program level for the passenger on the itinerary.</summary>
    [JsonProperty("airlineLoyaltyStatus")]
    public string? AirlineLoyaltyStatus { get; set; }

    /// <summary>Passenger's residence country defined in ISO 3166-1 alpha-2.</summary>
    [JsonProperty("countryCode")]
    public string? CountryCode { get; set; }

    /// <summary>The date of birth of the passenger. Format YYYYMMDD</summary>
    [JsonProperty("dateOfBirth")]
    public string? DateOfBirth { get; set; }

    /// <summary>First name of the passenger This field is used by the following payment products: cards, 840</summary>
    [JsonProperty("firstName")]
    public string? FirstName { get; set; }

    /// <summary>Type of passenger on the itinerary.</summary>
    [JsonProperty("passengerType")]
    public string? PassengerType { get; set; }

    /// <summary>Surname of the passenger This field is used by the following payment products: cards, 840</summary>
    [JsonProperty("surname")]
    public string? Surname { get; set; }

    /// <summary>Surname prefix or middle name of the passenger This field is used by the following payment products: 840</summary>
    [JsonProperty("surnamePrefix")]
    public string? SurnamePrefix { get; set; }

    [JsonProperty("title")]
    public string? Title { get; set; }
}
