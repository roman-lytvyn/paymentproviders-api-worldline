using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PayoutStatusOutput
{
    /// <summary>Flag indicating if the payout can be cancelled true false</summary>
    [JsonProperty("isCancellable")]
    public bool? IsCancellable { get; set; }

    /// <summary>Highlevel status of the payment, payout or refund.</summary>
    [JsonProperty("statusCategory")]
    public string? StatusCategory { get; set; }

    /// <summary>Numeric status code of the legacy API. The value can also be found in the BackOffice and in report files.</summary>
    [JsonProperty("statusCode")]
    public long? StatusCode { get; set; }
}
