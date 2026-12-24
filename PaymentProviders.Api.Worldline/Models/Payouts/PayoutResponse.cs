using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PayoutResponse
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("payoutOutput")]
    public PayoutOutput? PayoutOutput { get; set; }

    /// <summary>Current high-level status of the payout in a human-readable form.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("statusOutput")]
    public PayoutStatusOutput? StatusOutput { get; set; }
}
