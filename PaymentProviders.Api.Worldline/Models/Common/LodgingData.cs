using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class LodgingData
{
    /// <summary>The date the guest checks into (or plans to check in to) the facility. Format YYYYMMDD</summary>
    [JsonProperty("checkInDate")]
    public string? CheckInDate { get; set; }
}
