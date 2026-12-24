using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class UpdateAuthorizationAdditionalDataRequest
{
    /// <summary>Object that holds car rental specific data</summary>
    [JsonProperty("carRentalData")]
    public CarRentalData? CarRentalData { get; set; }
}
