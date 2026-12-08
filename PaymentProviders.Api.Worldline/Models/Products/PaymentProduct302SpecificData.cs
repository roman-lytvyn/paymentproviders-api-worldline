using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProduct302SpecificData
{
    /// <summary>The networks that can be used in the current payment context. The strings that represent the networks in the array are identical to the strings that Apple uses in their documentation. For instance &amp;quot;Visa&amp;quot;.</summary>
    [JsonProperty("networks")]
    public List<string>? Networks { get; set; }
}
