using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class ExternalCardholderAuthenticationData
{
    /// <summary>Identifier of the authenticated transaction at the ACS/Issuer.</summary>
    [JsonProperty("acsTransactionId")]
    public string? AcsTransactionId { get; set; }

    /// <summary>Exemption code from Carte Bancaire (130) (unknown possible values so far -free format).</summary>
    [JsonProperty("appliedExemption")]
    public string? AppliedExemption { get; set; }

    /// <summary>The CAVV (cardholder authentication verification value) or AAV (accountholder authentication value) provides an authentication validation value. Note: This is mandatory for ECI 2 and 5.</summary>
    [JsonProperty("cavv")]
    public string? Cavv { get; set; }

    /// <summary>The algorithm, from your 3D Secure provider, used to generate the authentication CAVV. Note: Required when The 3D Secure authentication for the transaction is managed by a third-party 3D Secure authentication provider You process the transaction through Atos</summary>
    [JsonProperty("cavvAlgorithm")]
    public string? CavvAlgorithm { get; set; }

    /// <summary>The 3-D Secure Directory Server transaction ID that is used for the 3D Authentication Example: d4c849f8-24c6-4673-bf34-d0f822c81b16</summary>
    [JsonProperty("directoryServerTransactionId")]
    public string? DirectoryServerTransactionId { get; set; }

    /// <summary>Electronic Commerce Indicator provides authentication validation results returned after AUTHENTICATIONVALIDATION 0 = No authentication, Internet (no liability shift, not a 3D Secure transaction) 1 = Authentication attempted (MasterCard) 2 = Successful authentication (MasterCard) 5 = Successful authentication (Visa, Diners Club, Amex) 6 = Authentication attempted (Visa, Diners Club, Amex) 7 = No authentication, Internet (no liability shift, not a 3D Secure transaction) (empty) = Not checked or not enrolled</summary>
    [JsonProperty("eci")]
    public long? Eci { get; set; }

    /// <summary>3D Secure Flow used during this transaction.</summary>
    [JsonProperty("flow")]
    public string? Flow { get; set; }

    /// <summary>Global score calculated by the Carte Bancaire (130) Scoring platform. Possible values from 0 to 99.</summary>
    [JsonProperty("schemeRiskScore")]
    public long? SchemeRiskScore { get; set; }

    /// <summary>The 3-D Secure version used for the authentication. Possible values: v1 v2 1.0.2 2.1.0 2.2.0</summary>
    [JsonProperty("threeDSecureVersion")]
    public string? ThreeDSecureVersion { get; set; }

    /// <summary>The transaction ID that is used for the 3D Authentication</summary>
    [JsonProperty("xid")]
    public string? Xid { get; set; }
}
