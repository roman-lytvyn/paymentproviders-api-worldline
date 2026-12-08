using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class Product320Recurring
{
    /// <summary>first = This transaction is the first of a series of recurring transactions</summary>
    [JsonProperty("recurringPaymentSequenceIndicator")]
    public string? RecurringPaymentSequenceIndicator { get; set; }
}
