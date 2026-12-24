using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class TokenInfo
{
    /// <summary>The expiry date of the network token.</summary>
    [JsonProperty("expiryDate")]
    public string? ExpiryDate { get; set; }

    /// <summary>Temporary tokens have a lifespan of two hours and can only be used once.</summary>
    [JsonProperty("isTemporary")]
    public bool? IsTemporary { get; set; }

    /// <summary>The masked Primary Account Number (PAN).</summary>
    [JsonProperty("maskedPan")]
    public string? MaskedPan { get; set; }

    /// <summary>ID of the token</summary>
    [JsonProperty("tokenId")]
    public string? TokenId { get; set; }
}
