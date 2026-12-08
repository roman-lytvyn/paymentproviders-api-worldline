using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class SessionData
{
    /// <summary>Id of the created session</summary>
    [JsonProperty("hostedFieldsSessionId")]
    public string? HostedFieldsSessionId { get; set; }

    /// <summary>Locale used in the GUI towards the consumer.</summary>
    [JsonProperty("locale")]
    public string? Locale { get; set; }

    /// <summary>This is the URL to Worldline's payment platform.</summary>
    [JsonProperty("platformUrl")]
    public string? PlatformUrl { get; set; }

    /// <summary>The CSRF token used to authorize iframe's calls</summary>
    [JsonProperty("sessionToken")]
    public string? SessionToken { get; set; }

    /// <summary>This is a list of card tokens</summary>
    [JsonProperty("tokens")]
    public List<string>? Tokens { get; set; }
}
