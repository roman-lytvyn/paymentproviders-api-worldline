using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CreatePaymentResponse
{
    /// <summary>This object contains the details of the created payment.</summary>
    [JsonProperty("creationOutput")]
    public PaymentCreationOutput? CreationOutput { get; set; }

    /// <summary>This object contains the action, including the needed data, that you should perform next. This could involve showing instructions, displaying the transaction results, or redirecting to a third party to complete the payment.</summary>
    [JsonProperty("merchantAction")]
    public MerchantAction? MerchantAction { get; set; }

    /// <summary>This object holds the properties related to the payment.</summary>
    [JsonProperty("payment")]
    public PaymentResponse? Payment { get; set; }
}
