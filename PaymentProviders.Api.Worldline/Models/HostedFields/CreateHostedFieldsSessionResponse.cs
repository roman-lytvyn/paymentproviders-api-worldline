using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CreateHostedFieldsSessionResponse
{
    /// <summary>This is a list of validated, previously stored card tokens available for use in this checkout session.</summary>
    [JsonProperty("cardTokens")]
    public List<CardToken>? CardTokens { get; set; }

    /// <summary>Id of the created session</summary>
    [JsonProperty("hostedFieldsSessionId")]
    public string? HostedFieldsSessionId { get; set; }

    /// <summary>This is a list of tokens that failed validation.</summary>
    [JsonProperty("invalidTokens")]
    public List<string>? InvalidTokens { get; set; }

    /// <summary>This is the cryptographic hash used for Subresource Integrity validation.</summary>
    [JsonProperty("sdkSri")]
    public string? SdkSri { get; set; }

    /// <summary>The URL points to the hosted fields SDK.</summary>
    [JsonProperty("sdkUrl")]
    public string? SdkUrl { get; set; }

    /// <summary>This contains the data required to initialize the Hosted Fields SDK.</summary>
    [JsonProperty("sessionData")]
    public SessionData? SessionData { get; set; }
}
