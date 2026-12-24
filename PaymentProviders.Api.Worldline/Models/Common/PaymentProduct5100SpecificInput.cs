using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProduct5100SpecificInput
{
    /// <summary>Indicate whether to use a specific Cpay brand. Brands are configurable at the payment method level. See BackOffice Cpay configuration for allowed values.</summary>
    [JsonProperty("brand")]
    public string? Brand { get; set; }
}
