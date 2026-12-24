using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProduct320SpecificData
{
    /// <summary>The gateway identifier. You should use this when creating a tokenization specification .</summary>
    [JsonProperty("gateway")]
    public string? Gateway { get; set; }

    /// <summary>The networks that can be used in the current payment context. The strings that represent the networks in the array are identical to the strings that GooglePay uses in their documentation. For instance &amp;quot;Visa&amp;quot;.</summary>
    [JsonProperty("networks")]
    public List<string>? Networks { get; set; }
}
