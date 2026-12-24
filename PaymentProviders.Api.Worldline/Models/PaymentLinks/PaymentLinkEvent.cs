using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentLinkEvent
{
    /// <summary>The date and time the change occurred. The date will contain the UTC offset.</summary>
    [JsonProperty("dateTime")]
    public string? DateTime { get; set; }

    /// <summary>Details of the events. Ex.: email address or phone number of the recipient.</summary>
    [JsonProperty("details")]
    public string? Details { get; set; }

    /// <summary>The type of event that occurred.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
