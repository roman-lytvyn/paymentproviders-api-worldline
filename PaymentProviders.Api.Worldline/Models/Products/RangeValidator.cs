using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class RangeValidator
{
    [JsonProperty("maxValue")]
    public long? MaxValue { get; set; }

    [JsonProperty("minValue")]
    public long? MinValue { get; set; }
}
