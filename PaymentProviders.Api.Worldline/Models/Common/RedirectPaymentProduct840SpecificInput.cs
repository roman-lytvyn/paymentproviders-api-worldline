using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class RedirectPaymentProduct840SpecificInput
{
    [JsonProperty("javaScriptSdkFlow")]
    public bool? JavaScriptSdkFlow { get; set; }

    /// <summary>Indicates whether to use PayPal Express Checkout Shortcut. true = When shortcut is enabled, the consumer can select a shipping address during PayPal checkout. false = When shortcut is disabled, the consumer cannot change the shipping address. Default value is false. Please note that this field is ignored when order.additionalInput.typeInformation.purchaseType is set to &amp;quot;digital&amp;quot;</summary>
    [JsonProperty("addressSelectionAtPayPal")]
    public bool? AddressSelectionAtPayPal { get; set; }

    /// <summary>Free text field that you can use to support reconciliation flow.</summary>
    [JsonProperty("custom")]
    public string? Custom { get; set; }

    /// <summary>Indicates whether to allow PayPal Pay Later option. true = When option is enabled, the consumer can select the PayPal PayLater button given that the merchant meets the eligibility criteria from PayPal. false = When option is disabled, the consumer cannot select the PayPal PayLater button. Default value is true.</summary>
    [JsonProperty("payLater")]
    public bool? PayLater { get; set; }
}
