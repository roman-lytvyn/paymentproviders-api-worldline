using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class AuthenticationOptions
{
    /// <summary>Acquiring institution identification code as assigned by the 3DS Directory Server receiving the AReq message.</summary>
    [JsonProperty("acquirerBIN")]
    public string? AcquirerBIN { get; set; }

    /// <summary>Acquiring institution identification code.</summary>
    [JsonProperty("acquirerMerchantId")]
    public string? AcquirerMerchantId { get; set; }

    /// <summary>Code representing merchant’s type of business, product or service.</summary>
    [JsonProperty("merchantCategoryCode")]
    public string? MerchantCategoryCode { get; set; }

    /// <summary>ISO-3166 country code of the merchant.</summary>
    [JsonProperty("merchantCountryCode")]
    public string? MerchantCountryCode { get; set; }
}
