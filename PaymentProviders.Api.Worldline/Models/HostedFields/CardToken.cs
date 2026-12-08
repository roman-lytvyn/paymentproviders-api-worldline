using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CardToken
{
    /// <summary>The card holder's name on the card.</summary>
    [JsonProperty("cardholderName")]
    public string? CardholderName { get; set; }

    /// <summary>Expiry date of the card Format: MMYY</summary>
    [JsonProperty("expiryDate")]
    public string? ExpiryDate { get; set; }

    /// <summary>URL to the card product logo.</summary>
    [JsonProperty("logoUrl")]
    public string? LogoUrl { get; set; }

    /// <summary>The masked Primary Account Number (PAN).</summary>
    [JsonProperty("maskedPan")]
    public string? MaskedPan { get; set; }

    /// <summary>Payment product identifier - Please see Products documentation for a full overview of possible values.</summary>
    [JsonProperty("paymentProductId")]
    public long? PaymentProductId { get; set; }

    /// <summary>Product name of the card</summary>
    [JsonProperty("productName")]
    public string? ProductName { get; set; }

    /// <summary>This is a validated card token available for later use.</summary>
    [JsonProperty("token")]
    public string? Token { get; set; }
}
