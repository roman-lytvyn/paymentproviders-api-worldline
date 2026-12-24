using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CarRentalVehicleData
{
    /// <summary>This field contains a code that corresponds to the classification of the rental vehicle.</summary>
    [JsonProperty("classId")]
    public string? ClassId { get; set; }

    /// <summary>This field contains a unique identifier assigned by the taxi company to the vehicle.</summary>
    [JsonProperty("identificationNumber")]
    public string? IdentificationNumber { get; set; }
}
