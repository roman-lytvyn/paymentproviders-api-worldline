using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class RefundMobileMethodSpecificOutput
{
    /// <summary>The card network that was used for a mobile payment method operation</summary>
    [JsonProperty("network")]
    public string? Network { get; set; }

    [JsonProperty("totalAmountPaid")]
    public long? TotalAmountPaid { get; set; }

    [JsonProperty("totalAmountRefunded")]
    public long? TotalAmountRefunded { get; set; }
}
