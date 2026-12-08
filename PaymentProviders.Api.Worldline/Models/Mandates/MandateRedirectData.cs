using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class MandateRedirectData
{
    [JsonProperty("rETURNMAC")]
    public string? RETURNMAC { get; set; }

    /// <summary>The URL that the customer should be redirected to. Be sure to redirect using the GET method.</summary>
    [JsonProperty("redirectURL")]
    public string? RedirectURL { get; set; }
}
