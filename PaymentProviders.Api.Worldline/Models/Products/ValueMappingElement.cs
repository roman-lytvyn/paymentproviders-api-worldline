using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class ValueMappingElement
{
    [JsonProperty("displayElements")]
    public List<PaymentProductFieldDisplayElement>? DisplayElements { get; set; }

    /// <summary>Value corresponding to the key</summary>
    [JsonProperty("value")]
    public string? Value { get; set; }
}
