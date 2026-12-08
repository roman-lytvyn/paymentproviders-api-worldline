using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class MobilePaymentData
{
    /// <summary>The obfuscated DPAN. Only the last four digits are visible.</summary>
    [JsonProperty("dpan")]
    public string? Dpan { get; set; }

    /// <summary>Expiry date of the tokenized card. Format: MMYY</summary>
    [JsonProperty("expiryDate")]
    public string? ExpiryDate { get; set; }
}
