using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class LineItem
{
    /// <summary>Object containing amount and ISO currency code attributes</summary>
    [JsonProperty("amountOfMoney")]
    public AmountOfMoney? AmountOfMoney { get; set; }

    /// <summary>Object containing the line items of the invoice or shopping cart</summary>
    [JsonProperty("invoiceData")]
    public LineItemInvoiceData? InvoiceData { get; set; }

    /// <summary>Object containing additional information that when supplied can have a beneficial effect on the discountrates</summary>
    [JsonProperty("orderLineDetails")]
    public OrderLineDetails? OrderLineDetails { get; set; }

    /// <summary>Other information for specific payment methods.</summary>
    [JsonProperty("otherDetails")]
    public OtherDetails? OtherDetails { get; set; }
}
