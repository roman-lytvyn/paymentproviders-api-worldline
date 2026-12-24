using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CapturesResponse
{
    /// <summary>The list of all captures performed on the requested payment.</summary>
    [JsonProperty("captures")]
    public List<Capture>? Captures { get; set; }
}
