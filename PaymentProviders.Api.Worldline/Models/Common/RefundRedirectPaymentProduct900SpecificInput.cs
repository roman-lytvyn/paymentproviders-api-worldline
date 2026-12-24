using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class RefundRedirectPaymentProduct900SpecificInput
{
    /// <summary>The reason for the refund, required for Wero payments. This value is sent to the consumer’s bank as part of the Wero refund request and will be shown to the consumer in their banking application. If not provided, the value defaults to &amp;quot;Other&amp;quot;.</summary>
    [JsonProperty("refundReason")]
    public string? RefundReason { get; set; }
}
