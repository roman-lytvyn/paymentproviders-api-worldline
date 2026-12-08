using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class RefundOutput
{
    /// <summary>Object containing amount and ISO currency code attributes</summary>
    [JsonProperty("amountOfMoney")]
    public AmountOfMoney? AmountOfMoney { get; set; }

    [JsonProperty("amountPaid")]
    public long? AmountPaid { get; set; }

    [JsonProperty("cardRefundMethodSpecificOutput")]
    public RefundCardMethodSpecificOutput? CardRefundMethodSpecificOutput { get; set; }

    [JsonProperty("eWalletRefundMethodSpecificOutput")]
    public RefundEWalletMethodSpecificOutput? EWalletRefundMethodSpecificOutput { get; set; }

    /// <summary>It allows you to store additional parameters for the transaction in the format you prefer (e.g.-&amp;gt; key-value query string, JSON, etc.) These parameters are then echoed back to you in API GET calls and Webhook notifications. This field must not contain any personal data.</summary>
    [JsonProperty("merchantParameters")]
    public string? MerchantParameters { get; set; }

    [JsonProperty("mobileRefundMethodSpecificOutput")]
    public RefundMobileMethodSpecificOutput? MobileRefundMethodSpecificOutput { get; set; }

    /// <summary>Object that holds all reference properties that are linked to this transaction</summary>
    [JsonProperty("operationReferences")]
    public OperationPaymentReferences? OperationReferences { get; set; }

    /// <summary>Date and time when the current payment was first created</summary>
    [JsonProperty("paymentCreationDate")]
    public string? PaymentCreationDate { get; set; }

    /// <summary>Payment method identifier used by the our payment engine.</summary>
    [JsonProperty("paymentMethod")]
    public string? PaymentMethod { get; set; }

    [JsonProperty("redirectRefundMethodSpecificOutput")]
    public RefundRedirectMethodSpecificOutput? RedirectRefundMethodSpecificOutput { get; set; }

    /// <summary>Object that holds all reference properties that are linked to this transaction. Deprecated for capture/refund : Use operationReferences instead.</summary>
    [JsonProperty("references")]
    public PaymentReferences? References { get; set; }

    /// <summary>It is the server-side processing date and time of the transaction.</summary>
    [JsonProperty("transactionDate")]
    public string? TransactionDate { get; set; }
}
