using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class GetHostedTokenizationResponse
{
    [JsonProperty("token")]
    public TokenResponse? Token { get; set; }

    /// <summary>This is the status of the token in the hosted tokenization session. Possible values are: UNCHANGED - The token has not changed CREATED - The token has been created UPDATED - The token has been updated</summary>
    [JsonProperty("tokenStatus")]
    public string? TokenStatus { get; set; }
}
