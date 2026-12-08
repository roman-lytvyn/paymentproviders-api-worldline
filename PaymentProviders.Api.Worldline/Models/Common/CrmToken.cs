using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CrmToken
{
    /// <summary>A unique identifier that remains constant across different formats of the same card (whether used via wallets such as Apple Pay, Google Pay, etc., or the physical card), even if the tokenID may differ. The unique account identifier cannot be used to trigger a payment.</summary>
    [JsonProperty("uniqueAccountIdentifier")]
    public string? UniqueAccountIdentifier { get; set; }

    /// <summary>A unique identifier for the card that was tokenized. This identifier remains the same for a given card, even if the tokenID may differ. The unique card identifier cannot be used to trigger a payment.</summary>
    [JsonProperty("uniqueCardIdentifier")]
    public string? UniqueCardIdentifier { get; set; }
}
