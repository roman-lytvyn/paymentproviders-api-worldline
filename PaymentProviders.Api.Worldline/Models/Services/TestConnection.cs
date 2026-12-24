using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class TestConnection
{
    [JsonProperty("result")]
    public string? Result { get; set; }
}
