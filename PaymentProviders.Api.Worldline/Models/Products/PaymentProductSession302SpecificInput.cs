using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProductSession302SpecificInput
{
    /// <summary>A human-readable name for the merchant, as it would be displayed to the user within the Apple Pay interface.</summary>
    [JsonProperty("displayName")]
    public string? DisplayName { get; set; }

    /// <summary>The fully qualified domain name of the web page that will host the Apple Pay session.</summary>
    [JsonProperty("domainName")]
    public string? DomainName { get; set; }
}
