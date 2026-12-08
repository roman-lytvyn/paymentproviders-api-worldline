using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CardDataWithoutCvv
{
    /// <summary>The complete credit/debit card number (also known as the PAN) is always obfuscated in any of our responses.</summary>
    [JsonProperty("cardNumber")]
    public string? CardNumber { get; set; }

    /// <summary>The card holder's name on the card.</summary>
    [JsonProperty("cardholderName")]
    public string? CardholderName { get; set; }

    /// <summary>Expiry date of the card Format: MMYY</summary>
    [JsonProperty("expiryDate")]
    public string? ExpiryDate { get; set; }
}
