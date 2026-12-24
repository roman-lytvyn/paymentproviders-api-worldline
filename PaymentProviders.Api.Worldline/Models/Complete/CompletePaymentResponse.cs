using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CompletePaymentResponse
{
    /// <summary>Deprecated: This field is not used by any payment product</summary>
    [JsonProperty("creationOutput")]
    public PaymentCreationOutput? CreationOutput { get; set; }

    /// <summary>Deprecated: This field is not used by any payment product</summary>
    [JsonProperty("merchantAction")]
    public MerchantAction? MerchantAction { get; set; }

    /// <summary>This object holds the properties related to the payment.</summary>
    [JsonProperty("payment")]
    public PaymentResponse? Payment { get; set; }
}
