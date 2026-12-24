using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class FixedListValidator
{
    [JsonProperty("allowedValues")]
    public List<string>? AllowedValues { get; set; }
}
