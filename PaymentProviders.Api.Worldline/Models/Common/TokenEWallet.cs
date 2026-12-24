using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class TokenEWallet
{
    [JsonProperty("alias")]
    public string? Alias { get; set; }

    [JsonProperty("customer")]
    public CustomerToken? Customer { get; set; }
}
