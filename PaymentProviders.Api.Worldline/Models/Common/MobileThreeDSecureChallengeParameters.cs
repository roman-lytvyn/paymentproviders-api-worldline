using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class MobileThreeDSecureChallengeParameters
{
    /// <summary>The unique identifier assigned by the EMVCo Secretariat upon testing and approval.</summary>
    [JsonProperty("acsReferenceNumber")]
    public string? AcsReferenceNumber { get; set; }

    /// <summary>Contains the JWS object created by the ACS for the challenge (ARes).</summary>
    [JsonProperty("acsSignedContent")]
    public string? AcsSignedContent { get; set; }

    /// <summary>The ACS Transaction ID for a prior 3-D Secure authenticated transaction (for example, the first recurring transaction that was authenticated with the customer).</summary>
    [JsonProperty("acsTransactionId")]
    public string? AcsTransactionId { get; set; }

    /// <summary>The 3-D Secure version 2 transaction ID that is used for the 3D Authentication</summary>
    [JsonProperty("threeDServerTransactionId")]
    public string? ThreeDServerTransactionId { get; set; }
}
