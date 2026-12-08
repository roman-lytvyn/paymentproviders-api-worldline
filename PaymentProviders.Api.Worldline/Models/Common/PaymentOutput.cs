using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentOutput
{
    /// <summary>Amount that has been acquired by the Acquirer</summary>
    [JsonProperty("acquiredAmount")]
    public AmountOfMoney? AcquiredAmount { get; set; }

    /// <summary>Object containing amount and ISO currency code attributes</summary>
    [JsonProperty("amountOfMoney")]
    public AmountOfMoney? AmountOfMoney { get; set; }

    [JsonProperty("amountPaid")]
    public long? AmountPaid { get; set; }

    /// <summary>Object containing the card payment method details</summary>
    [JsonProperty("cardPaymentMethodSpecificOutput")]
    public CardPaymentMethodSpecificOutput? CardPaymentMethodSpecificOutput { get; set; }

    /// <summary>Object containing the details of the customer</summary>
    [JsonProperty("customer")]
    public CustomerOutput? Customer { get; set; }

    /// <summary>Object to apply a discount to the total basket by adding a discount line.</summary>
    [JsonProperty("discount")]
    public Discount? Discount { get; set; }

    /// <summary>It allows you to store additional parameters for the transaction in the format you prefer (e.g.-&amp;gt; key-value query string, JSON, etc.) These parameters are then echoed back to you in API GET calls and Webhook notifications. This field must not contain any personal data.</summary>
    [JsonProperty("merchantParameters")]
    public string? MerchantParameters { get; set; }

    /// <summary>Object containing the mobile payment method details</summary>
    [JsonProperty("mobilePaymentMethodSpecificOutput")]
    public MobilePaymentMethodSpecificOutput? MobilePaymentMethodSpecificOutput { get; set; }

    /// <summary>Date and time when the current payment was first created</summary>
    [JsonProperty("paymentCreationDate")]
    public string? PaymentCreationDate { get; set; }

    /// <summary>Payment method identifier used by the our payment engine.</summary>
    [JsonProperty("paymentMethod")]
    public string? PaymentMethod { get; set; }

    /// <summary>Object containing the redirect payment product details</summary>
    [JsonProperty("redirectPaymentMethodSpecificOutput")]
    public RedirectPaymentMethodSpecificOutput? RedirectPaymentMethodSpecificOutput { get; set; }

    /// <summary>Object that holds all reference properties that are linked to this transaction. Deprecated for capture/refund : Use operationReferences instead.</summary>
    [JsonProperty("references")]
    public PaymentReferences? References { get; set; }

    /// <summary>Object containing the SEPA direct debit details</summary>
    [JsonProperty("sepaDirectDebitPaymentMethodSpecificOutput")]
    public SepaDirectDebitPaymentMethodSpecificOutput? SepaDirectDebitPaymentMethodSpecificOutput { get; set; }

    /// <summary>Object containing specific surcharging attributes applied to an order.</summary>
    [JsonProperty("surchargeSpecificOutput")]
    public SurchargeSpecificOutput? SurchargeSpecificOutput { get; set; }

    /// <summary>It is the server-side processing date and time of the transaction.</summary>
    [JsonProperty("transactionDate")]
    public string? TransactionDate { get; set; }
}
