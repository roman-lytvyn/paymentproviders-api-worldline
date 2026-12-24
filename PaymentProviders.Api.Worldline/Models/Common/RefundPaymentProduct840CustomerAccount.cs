using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class RefundPaymentProduct840CustomerAccount
{
    [JsonProperty("customerAccountStatus")]
    public string? CustomerAccountStatus { get; set; }

    [JsonProperty("customerAddressStatus")]
    public string? CustomerAddressStatus { get; set; }

    /// <summary>The unique identifier of a PayPal account and will never change in the life cycle of a PayPal account</summary>
    [JsonProperty("payerId")]
    public string? PayerId { get; set; }
}
