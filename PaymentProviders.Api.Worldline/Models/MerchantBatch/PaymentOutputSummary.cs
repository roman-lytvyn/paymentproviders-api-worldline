using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentOutputSummary
{
    /// <summary>Object containing amount and ISO currency code attributes</summary>
    [JsonProperty("amountOfMoney")]
    public AmountOfMoney? AmountOfMoney { get; set; }

    /// <summary>Summary of card payment method details for reporting</summary>
    [JsonProperty("cardPaymentMethodSpecificOutput")]
    public CardPaymentMethodSpecificOutputSummary? CardPaymentMethodSpecificOutput { get; set; }

    /// <summary>Object that holds all reference properties that are linked to this transaction. Deprecated for capture/refund : Use operationReferences instead.</summary>
    [JsonProperty("references")]
    public PaymentReferences? References { get; set; }

    /// <summary>Date and time the payment was created in UTC</summary>
    [JsonProperty("transactionDate")]
    public string? TransactionDate { get; set; }
}
