using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProduct5402SpecificOutput
{
    /// <summary>The specific meal voucher brand used for the transaction</summary>
    [JsonProperty("brand")]
    public string? Brand { get; set; }
}
