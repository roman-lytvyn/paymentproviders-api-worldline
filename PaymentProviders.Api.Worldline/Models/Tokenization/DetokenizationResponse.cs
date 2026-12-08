using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class DetokenizationResponse
{
    /// <summary>The response contains an array of detokenized data for the provided token IDs, which includes card details and expiration dates.</summary>
    [JsonProperty("tokens")]
    public List<DetokenizedTokenResponse>? Tokens { get; set; }
}
