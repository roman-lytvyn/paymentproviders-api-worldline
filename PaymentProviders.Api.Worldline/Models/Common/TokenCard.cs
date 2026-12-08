using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class TokenCard
{
    /// <summary>An alias for the token. This can be used to visually represent the token.</summary>
    [JsonProperty("alias")]
    public string? Alias { get; set; }

    [JsonProperty("data")]
    public TokenCardData? Data { get; set; }
}
