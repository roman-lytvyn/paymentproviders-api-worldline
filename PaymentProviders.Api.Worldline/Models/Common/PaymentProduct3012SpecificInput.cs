using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProduct3012SpecificInput
{
    /// <summary>Indicate whether 3D Secure authentication should be forced.</summary>
    [JsonProperty("forceAuthentication")]
    public bool? ForceAuthentication { get; set; }

    /// <summary>Indicate whether its a deferred payment.</summary>
    [JsonProperty("isDeferredPayment")]
    public bool? IsDeferredPayment { get; set; }

    /// <summary>Indicate whether its wallet initiated payment.</summary>
    [JsonProperty("isWipTransaction")]
    public bool? IsWipTransaction { get; set; }

    /// <summary>Indicates how the cardholder was authenticated to the Merchant Wallet in the context of the transaction to which the BEPAF is attached 01 = Username/password or PIN login successfully performed by cardholder. 02 = Authentication through Secret/Private Key in Secure Hardware Solution was successfully performed. 04 = Authentication through Secret/Private Key in Secure Software Solution (for example, mobile App) was successfully performed. 08 = Location-based Authentication was successfully performed. 10 = Environmental Authentication in Secure Software Solution (mobile App) was successfully performed. 20 = Behavioral Analysis was successfully performed. 40 = Biometrics Authentication was successfully performed. 80 = Out of band user authentication was successfully performed.</summary>
    [JsonProperty("wipMerchantAuthenticationMethod")]
    public string? WipMerchantAuthenticationMethod { get; set; }
}
