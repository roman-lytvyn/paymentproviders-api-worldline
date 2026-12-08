using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class MandateMerchantAction
{
    /// <summary>Action merchants needs to take in the online mandate process. Possible values are: REDIRECT - The customer needs to be redirected using the details found in redirectData</summary>
    [JsonProperty("actionType")]
    public string? ActionType { get; set; }

    /// <summary>Object containing all data needed to redirect the customer</summary>
    [JsonProperty("redirectData")]
    public MandateRedirectData? RedirectData { get; set; }
}
