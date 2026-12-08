using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class TokenCardSpecificInput
{
    /// <summary>Object containing the token details for a card</summary>
    [JsonProperty("data")]
    public TokenData? Data { get; set; }
}
