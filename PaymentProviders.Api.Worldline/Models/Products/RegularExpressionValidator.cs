using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class RegularExpressionValidator
{
    [JsonProperty("regularExpression")]
    public string? RegularExpression { get; set; }
}
