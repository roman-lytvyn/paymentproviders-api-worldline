using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class TokenCardData
{
    /// <summary>Card BIN details</summary>
    [JsonProperty("cardBinDetails")]
    public CardBinDetails? CardBinDetails { get; set; }

    [JsonProperty("cardWithoutCvv")]
    public CardWithoutCvv? CardWithoutCvv { get; set; }

    /// <summary>For cobranded cards, this field indicates the brand selection method: default - The holder implicitly accepted the default brand. alternative - The holder explicitly selected an alternative brand. notApplicable - The card is not cobranded.</summary>
    [JsonProperty("cobrandSelectionIndicator")]
    public string? CobrandSelectionIndicator { get; set; }
}
