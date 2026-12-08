using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class RefundRedirectPaymentMethodSpecificInput
{
    /// <summary>Object containing specific input required for Wero refunds (Payment product ID 900).</summary>
    [JsonProperty("refundRedirectPaymentProduct900SpecificInput")]
    public RefundRedirectPaymentProduct900SpecificInput? RefundRedirectPaymentProduct900SpecificInput { get; set; }
}
