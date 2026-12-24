using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class VisaAuthenticationOptions
{
    /// <summary>Acquirer identification code as assigned by the Directory Server.</summary>
    [JsonProperty("acquirerBIN")]
    public string? AcquirerBIN { get; set; }

    /// <summary>Acquirer-assigned Merchant identifier.</summary>
    [JsonProperty("acquirerMerchantId")]
    public string? AcquirerMerchantId { get; set; }

    /// <summary>Merchant name assigned by the Acquirer or Payment System.</summary>
    [JsonProperty("merchantName")]
    public string? MerchantName { get; set; }
}
