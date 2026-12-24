using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CurrencyConversionInput
{
    /// <summary>Dynamic Currency Conversion(DCC) Proposal accepted by user</summary>
    [JsonProperty("acceptedByUser")]
    public bool? AcceptedByUser { get; set; }

    /// <summary>Dynamic Currency Conversion(DCC) Session Id that was previously returned by rate enquiry (/dccrate).</summary>
    [JsonProperty("dccSessionId")]
    public string? DccSessionId { get; set; }
}
