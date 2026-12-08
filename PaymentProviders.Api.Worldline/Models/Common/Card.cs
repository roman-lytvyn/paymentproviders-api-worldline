using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class Card
{
    /// <summary>The complete credit/debit card number (also known as the PAN) is always obfuscated in any of our responses.</summary>
    [JsonProperty("cardNumber")]
    public string? CardNumber { get; set; }

    /// <summary>The card holder's name on the card.</summary>
    [JsonProperty("cardholderName")]
    public string? CardholderName { get; set; }

    /// <summary>Card Verification Value, a 3 or 4 digit code used as an additional security feature for card not present transactions.</summary>
    [JsonProperty("cvv")]
    public string? Cvv { get; set; }

    /// <summary>Expiry date of the card Format: MMYY</summary>
    [JsonProperty("expiryDate")]
    public string? ExpiryDate { get; set; }
}
