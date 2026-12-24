using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentSummary
{
    /// <summary>This is our unique payment transaction identifier.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Summary of payment output details</summary>
    [JsonProperty("paymentOutput")]
    public PaymentOutputSummary? PaymentOutput { get; set; }

    /// <summary>Current high-level status of the payment in a human-readable form.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Summary of payment status output with essential information</summary>
    [JsonProperty("statusOutput")]
    public PaymentStatusOutputSummary? StatusOutput { get; set; }
}
