using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class SessionRequest
{
    /// <summary>List of previously stored tokens linked to the customer that wants to checkout.</summary>
    [JsonProperty("tokens")]
    public List<string>? Tokens { get; set; }
}
