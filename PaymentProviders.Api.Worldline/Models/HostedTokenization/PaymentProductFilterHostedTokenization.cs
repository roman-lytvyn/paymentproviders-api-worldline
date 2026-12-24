using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProductFilterHostedTokenization
{
    /// <summary>List containing all payment product ids that should either be restricted to in or excluded from the payment context.</summary>
    [JsonProperty("products")]
    public List<long>? Products { get; set; }
}
