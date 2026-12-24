using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class ThreeDSecureData
{
    /// <summary>The ACS Transaction ID for a prior 3-D Secure authenticated transaction (for example, the first recurring transaction that was authenticated with the customer)</summary>
    [JsonProperty("acsTransactionId")]
    public string? AcsTransactionId { get; set; }

    /// <summary>Method of authentication used for this transaction. Possible values: frictionless = The authentication went without a challenge challenged = Cardholder was challenged avs-verified = The authentication was verified by AVS other = Another issuer method was used to authenticate this transaction</summary>
    [JsonProperty("method")]
    public string? Method { get; set; }

    /// <summary>Timestamp in UTC (YYYYMMDDHHmm) of the 3-D Secure authentication of this transaction</summary>
    [JsonProperty("utcTimestamp")]
    public string? UtcTimestamp { get; set; }
}
