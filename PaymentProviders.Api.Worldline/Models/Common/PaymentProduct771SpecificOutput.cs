using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProduct771SpecificOutput
{
    /// <summary>Unique reference to a Mandate</summary>
    [JsonProperty("mandateReference")]
    public string? MandateReference { get; set; }
}
