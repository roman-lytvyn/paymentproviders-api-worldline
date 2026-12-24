using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class LengthValidator
{
    [JsonProperty("maxLength")]
    public long? MaxLength { get; set; }

    [JsonProperty("minLength")]
    public long? MinLength { get; set; }
}
