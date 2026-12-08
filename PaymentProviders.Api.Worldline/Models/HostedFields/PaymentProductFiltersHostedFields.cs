using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProductFiltersHostedFields
{
    /// <summary>List containing all payment product ids that should either be restricted to in or excluded from the payment context.</summary>
    [JsonProperty("exclude")]
    public List<long>? Exclude { get; set; }

    /// <summary>List containing all payment product ids that should either be restricted to in or excluded from the payment context.</summary>
    [JsonProperty("restrictTo")]
    public List<long>? RestrictTo { get; set; }
}
