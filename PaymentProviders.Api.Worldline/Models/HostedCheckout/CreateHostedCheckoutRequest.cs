using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CreateHostedCheckoutRequest
{
    /// <summary>Object containing the specific input details for card payments</summary>
    [JsonProperty("cardPaymentMethodSpecificInput")]
    public CardPaymentMethodSpecificInputBase? CardPaymentMethodSpecificInput { get; set; }

    /// <summary>This section will contain feedback Urls to provide feedback on the payment.</summary>
    [JsonProperty("feedbacks")]
    public Feedbacks? Feedbacks { get; set; }

    /// <summary>Object containing additional data that will be used to assess the risk of fraud</summary>
    [JsonProperty("fraudFields")]
    public FraudFields? FraudFields { get; set; }

    /// <summary>Object containing hosted checkout specific data</summary>
    [JsonProperty("hostedCheckoutSpecificInput")]
    public HostedCheckoutSpecificInput? HostedCheckoutSpecificInput { get; set; }

    /// <summary>Object containing the specific input details for mobile payments</summary>
    [JsonProperty("mobilePaymentMethodSpecificInput")]
    public MobilePaymentMethodHostedCheckoutSpecificInput? MobilePaymentMethodSpecificInput { get; set; }

    /// <summary>The order object contains order-related data; Please note that this object is required to submit the amount.</summary>
    [JsonProperty("order")]
    public Order? Order { get; set; }

    /// <summary>Object containing the specific input details for payments that involve redirects to 3rd parties to complete, like iDeal and PayPal</summary>
    [JsonProperty("redirectPaymentMethodSpecificInput")]
    public RedirectPaymentMethodSpecificInput? RedirectPaymentMethodSpecificInput { get; set; }

    /// <summary>Object containing the specific input details for SEPA direct debit payments</summary>
    [JsonProperty("sepaDirectDebitPaymentMethodSpecificInput")]
    public SepaDirectDebitPaymentMethodSpecificInputBase? SepaDirectDebitPaymentMethodSpecificInput { get; set; }
}
