using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PayoutOutput
{
    /// <summary>Object containing amount and ISO currency code attributes</summary>
    [JsonProperty("amountOfMoney")]
    public AmountOfMoney? AmountOfMoney { get; set; }

    /// <summary>Date and time when the current payment was first created</summary>
    [JsonProperty("paymentCreationDate")]
    public string? PaymentCreationDate { get; set; }

    /// <summary>Object containing the card payment method details in a Payout context</summary>
    [JsonProperty("payoutCardPaymentMethodSpecificOutput")]
    public PayoutCardPaymentMethodSpecificOutput? PayoutCardPaymentMethodSpecificOutput { get; set; }

    /// <summary>Allows you to additionally specify the reason for initiating the payout for authorization purposes. If this field is not specified, authorization of the payment will be made according to your merchant profile. Possible values are: Gambling Refund Loyalty</summary>
    [JsonProperty("payoutReason")]
    public string? PayoutReason { get; set; }

    /// <summary>Object that holds all reference properties that are linked to this transaction. Deprecated for capture/refund : Use operationReferences instead.</summary>
    [JsonProperty("references")]
    public PaymentReferences? References { get; set; }

    /// <summary>It is the server-side processing date and time of the transaction.</summary>
    [JsonProperty("transactionDate")]
    public string? TransactionDate { get; set; }
}
