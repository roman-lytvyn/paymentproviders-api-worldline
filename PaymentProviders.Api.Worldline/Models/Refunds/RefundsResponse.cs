using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class RefundsResponse
{
    /// <summary>The list of all refunds performed on the requested payment.</summary>
    [JsonProperty("refunds")]
    public List<RefundResponse>? Refunds { get; set; }
}
