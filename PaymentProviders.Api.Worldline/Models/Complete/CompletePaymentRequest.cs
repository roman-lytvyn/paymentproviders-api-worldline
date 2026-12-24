using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CompletePaymentRequest
{
    [JsonProperty("cardPaymentMethodSpecificInput")]
    public CompletePaymentCardPaymentMethodSpecificInput? CardPaymentMethodSpecificInput { get; set; }

    /// <summary>The order object contains order-related data; Please note that this object is required to submit the amount.</summary>
    [JsonProperty("order")]
    public Order? Order { get; set; }
}
