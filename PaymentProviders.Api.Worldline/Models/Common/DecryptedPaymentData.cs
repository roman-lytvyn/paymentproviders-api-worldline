using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class DecryptedPaymentData
{
    /// <summary>Card holder's name on the card. For Apple Pay, maps to the cardholderName property in the encrypted payment data.</summary>
    [JsonProperty("cardholderName")]
    public string? CardholderName { get; set; }

    /// <summary>The 3D secure online payment cryptogram. For Apple Pay, maps to the paymentData.onlinePaymentCryptogram property in the encrypted payment data. For Google Pay, maps to the paymentMethodDetails.3dsCryptogram property in the encrypted payment data. Not allowed for Google Pay if the paymentMethod is CARD.</summary>
    [JsonProperty("cryptogram")]
    public string? Cryptogram { get; set; }

    /// <summary>The device specific PAN. For Apple Pay, maps to the applicationPrimaryAccountNumber property in the encrypted payment.</summary>
    [JsonProperty("dpan")]
    public string? Dpan { get; set; }

    /// <summary>Electronic Commerce Indicator. For Apple Pay, maps to the paymentData.eciIndicator property in the encrypted payment data.</summary>
    [JsonProperty("eci")]
    public long? Eci { get; set; }

    /// <summary>Expiry date of the card Format: MMYY. For Apple Pay, maps to the applicationExpirationDate property in the encrypted payment data. This property is formatted as YYMMDD, so this needs to be converted to get a correctly formatted expiry date</summary>
    [JsonProperty("expiryDate")]
    public string? ExpiryDate { get; set; }
}
