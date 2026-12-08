using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class OperationOutput
{
    /// <summary>Object containing amount and ISO currency code attributes</summary>
    [JsonProperty("amountOfMoney")]
    public AmountOfMoney? AmountOfMoney { get; set; }

    /// <summary>This is our unique payment transaction identifier.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Object that holds all reference properties that are linked to this transaction</summary>
    [JsonProperty("operationReferences")]
    public OperationPaymentReferences? OperationReferences { get; set; }

    /// <summary>Payment method identifier used by the our payment engine.</summary>
    [JsonProperty("paymentMethod")]
    public string? PaymentMethod { get; set; }

    /// <summary>Object that holds all reference properties that are linked to this transaction. Deprecated for capture/refund : Use operationReferences instead.</summary>
    [JsonProperty("references")]
    public PaymentReferences? References { get; set; }

    /// <summary>Current high-level status of the payment in a human-readable form.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>This object has the numeric representation of the current payment status, the timestamp of the last status change, and the performable action on the current payment resource. In case of failed payments and negative scenarios, detailed error information is listed.</summary>
    [JsonProperty("statusOutput")]
    public PaymentStatusOutput? StatusOutput { get; set; }

    /// <summary>It is the server-side processing date and time of the transaction.</summary>
    [JsonProperty("transactionDate")]
    public string? TransactionDate { get; set; }
}
