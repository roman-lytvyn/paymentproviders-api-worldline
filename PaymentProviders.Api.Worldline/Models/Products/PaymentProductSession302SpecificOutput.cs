using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProductSession302SpecificOutput
{
    /// <summary>The payment session object that must be passed to the Apple Pay API on the client side to initialize the Apple Pay payment sheet.</summary>
    [JsonProperty("session")]
    public string? Session { get; set; }
}
