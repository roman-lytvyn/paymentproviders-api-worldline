using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class RefundRedirectMethodSpecificOutput
{
    [JsonProperty("totalAmountPaid")]
    public long? TotalAmountPaid { get; set; }

    [JsonProperty("totalAmountRefunded")]
    public long? TotalAmountRefunded { get; set; }
}
