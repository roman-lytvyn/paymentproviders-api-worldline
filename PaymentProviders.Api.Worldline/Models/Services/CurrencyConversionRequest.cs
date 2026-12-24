using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CurrencyConversionRequest
{
    [JsonProperty("cardSource")]
    public DccCardSource? CardSource { get; set; }

    [JsonProperty("transaction")]
    public Transaction? Transaction { get; set; }
}
