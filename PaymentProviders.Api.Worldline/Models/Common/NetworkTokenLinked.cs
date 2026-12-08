using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class NetworkTokenLinked
{
    /// <summary>The expiry date of the network token. Format: MMYY</summary>
    [JsonProperty("expiryDate")]
    public string? ExpiryDate { get; set; }

    /// <summary>The masked Payment Token associated with the Card used for the purchase. Note: This is called Payment Token in the EMVCo documentation.</summary>
    [JsonProperty("maskedToken")]
    public string? MaskedToken { get; set; }

    /// <summary>Describes the state of the linked network token: requested - A Network Token has been requested from the scheme. denied - A Network Token request has been denied from the scheme. active - The linked Network Token is active and can be used for the subsequent payment in the payment series. suspended - The linked Network Token is suspended and can not be used for the subsequent payment in the payment series. Instead PAN details would be used for the subsequent payment in the payment series. deleted - The linked Network Token is deleted and can not be used for the subsequent payment in the payment series. Instead PAN details would be used for the subsequent payment in the payment series. failed - An attempt was made to request a Network Token, but it was not successful.</summary>
    [JsonProperty("tokenState")]
    public string? TokenState { get; set; }
}
