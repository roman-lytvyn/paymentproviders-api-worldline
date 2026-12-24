using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class ValidateCredentialsResponse
{
    /// <summary>The webhooks validation was OK (Valid) or not OK (Invalid).</summary>
    [JsonProperty("result")]
    public string? Result { get; set; }
}
