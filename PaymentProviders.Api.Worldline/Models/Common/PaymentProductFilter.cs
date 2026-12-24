using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProductFilter
{
    /// <summary>List containing all payment product groups that should either be restricted to in or excluded from the payment context. Currently, there is only one group, called 'cards'.</summary>
    [JsonProperty("groups")]
    public List<string>? Groups { get; set; }

    /// <summary>List containing all payment product ids that should either be restricted to in or excluded from the payment context.</summary>
    [JsonProperty("products")]
    public List<long>? Products { get; set; }
}
