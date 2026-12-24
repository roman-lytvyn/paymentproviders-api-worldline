using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class TokenData
{
    /// <summary>Object containing card details</summary>
    [JsonProperty("card")]
    public Card? Card { get; set; }

    /// <summary>For cobranded cards, this field indicates the brand selection method: default - The holder implicitly accepted the default brand. alternative - The holder explicitly selected an alternative brand. notApplicable - The card is not cobranded.</summary>
    [JsonProperty("cobrandSelectionIndicator")]
    public string? CobrandSelectionIndicator { get; set; }
}
