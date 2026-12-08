using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class SessionDetails
{
    /// <summary>Session identifier from where this payment originates from. Depends on the session type: ex: For PayByLink: id is the corresponding paymentLinkId.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Session type. This denotes the origin of the session. For example PayByLink, HostedTokenization, etc.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
