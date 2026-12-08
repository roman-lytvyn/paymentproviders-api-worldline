using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class GetHostedFieldsSessionResponse
{
    /// <summary>The ID of the hosted fields session.</summary>
    [JsonProperty("sessionId")]
    public string? SessionId { get; set; }

    /// <summary>Object containing token information that is used in the hosted fields session</summary>
    [JsonProperty("token")]
    public TokenInfo? Token { get; set; }
}
