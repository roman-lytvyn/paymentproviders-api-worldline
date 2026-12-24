using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CreateHostedTokenizationResponse
{
    /// <summary>Tokens referencing expired cards are returned in this array. These tokens can be used in the hosted tokenization session but you must ensure that the expiry date fields are displayed in the form in order to be updated. If you are using the option &amp;quot;hideTokenFields&amp;quot;, these tokens should not be proposed to the customers.</summary>
    [JsonProperty("expiredCardTokens")]
    public List<string>? ExpiredCardTokens { get; set; }

    /// <summary>The ID of the Hosted Tokenization Session</summary>
    [JsonProperty("hostedTokenizationId")]
    public string? HostedTokenizationId { get; set; }

    /// <summary>The URL you can use in your JavaScript when instantiating the Tokenizer.</summary>
    [JsonProperty("hostedTokenizationUrl")]
    public string? HostedTokenizationUrl { get; set; }

    /// <summary>Tokens that are submitted in the request are validated. Tokens that cannot be used in the current session are returned in this array. These tokens might not be valid anymore. The validity of tokens can be verified using the Get token endpoint.</summary>
    [JsonProperty("invalidTokens")]
    public List<string>? InvalidTokens { get; set; }

    [JsonProperty("partialRedirectUrl")]
    public string? PartialRedirectUrl { get; set; }

    /// <summary>This is the cryptographic hash used for Subresource Integrity validation.</summary>
    [JsonProperty("sri")]
    public string? Sri { get; set; }
}
