using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CreatePaymentLinkRequest
{
    /// <summary>Object containing the specific input details for card payments</summary>
    [JsonProperty("cardPaymentMethodSpecificInput")]
    public CardPaymentMethodSpecificInputBase? CardPaymentMethodSpecificInput { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Indicates whether to include a QR code in the response. When set to true, the response will contain a Base64 encoded QR code image containing the payment link URL.</summary>
    [JsonProperty("displayQRCode")]
    public bool? DisplayQRCode { get; set; }

    [JsonProperty("expirationDate")]
    public string? ExpirationDate { get; set; }

    /// <summary>This section will contain feedback Urls to provide feedback on the payment.</summary>
    [JsonProperty("feedbacks")]
    public Feedbacks? Feedbacks { get; set; }

    /// <summary>Object containing additional data that will be used to assess the risk of fraud</summary>
    [JsonProperty("fraudFields")]
    public FraudFields? FraudFields { get; set; }

    /// <summary>Object containing hosted checkout specific data</summary>
    [JsonProperty("hostedCheckoutSpecificInput")]
    public HostedCheckoutSpecificInput? HostedCheckoutSpecificInput { get; set; }

    /// <summary>Indicates if the payment link can be used multiple times. The default value for this property is false</summary>
    [JsonProperty("isReusableLink")]
    public bool? IsReusableLink { get; set; }

    /// <summary>Object containing the specific input details for mobile payments</summary>
    [JsonProperty("mobilePaymentMethodSpecificInput")]
    public MobilePaymentMethodHostedCheckoutSpecificInput? MobilePaymentMethodSpecificInput { get; set; }

    /// <summary>The order object contains order-related data; Please note that this object is required to submit the amount.</summary>
    [JsonProperty("order")]
    public Order? Order { get; set; }

    /// <summary>An object containing the details of the related payment input. Deprecated: All properties in paymentLinkOrder are deprecated. Use corresponding values as noted below: | Property | Replacement | | - | - | | merchantReference | references/merchantReference | | amount | order/amountOfMoney | | surchargeSpecificInput | order/surchargeSpecificInput |</summary>
    [JsonProperty("paymentLinkOrder")]
    public PaymentLinkOrderInput? PaymentLinkOrder { get; set; }

    /// <summary>An object containing details specific to payment link creation</summary>
    [JsonProperty("paymentLinkSpecificInput")]
    public PaymentLinkSpecificInput? PaymentLinkSpecificInput { get; set; }

    [JsonProperty("recipientName")]
    public string? RecipientName { get; set; }

    /// <summary>Object containing the specific input details for payments that involve redirects to 3rd parties to complete, like iDeal and PayPal</summary>
    [JsonProperty("redirectPaymentMethodSpecificInput")]
    public RedirectPaymentMethodSpecificInput? RedirectPaymentMethodSpecificInput { get; set; }

    /// <summary>Object containing the specific input details for SEPA direct debit payments</summary>
    [JsonProperty("sepaDirectDebitPaymentMethodSpecificInput")]
    public SepaDirectDebitPaymentMethodSpecificInputBase? SepaDirectDebitPaymentMethodSpecificInput { get; set; }
}
