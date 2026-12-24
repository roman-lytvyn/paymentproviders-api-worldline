using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class ApplePayRecurringPaymentRequest
{
    /// <summary>A localized billing agreement that the payment sheet displays to the user before the user authorizes the payment.</summary>
    [JsonProperty("billingAgreement")]
    public string? BillingAgreement { get; set; }

    /// <summary>A URL to a web page where the user can update or delete the payment method for the recurring payment.</summary>
    [JsonProperty("managementUrl")]
    public string? ManagementUrl { get; set; }

    /// <summary>A description of the recurring payment that Apple Pay displays to the user in the payment sheet.</summary>
    [JsonProperty("paymentDescription")]
    public string? PaymentDescription { get; set; }

    /// <summary>Object containing specific data regarding Apple Pay recurring regular payment</summary>
    [JsonProperty("regularBilling")]
    public ApplePayLineItem? RegularBilling { get; set; }

    /// <summary>Object containing specific data regarding Apple Pay recurring trial payment</summary>
    [JsonProperty("trialBilling")]
    public ApplePayLineItem? TrialBilling { get; set; }
}
