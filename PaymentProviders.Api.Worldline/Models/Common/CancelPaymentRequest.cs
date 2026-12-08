using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CancelPaymentRequest
{
    /// <summary>Object containing amount and ISO currency code attributes</summary>
    [JsonProperty("amountOfMoney")]
    public AmountOfMoney? AmountOfMoney { get; set; }

    /// <summary>This property indicates whether this will be the final operation. The default value for this property is false.</summary>
    [JsonProperty("isFinal")]
    public bool? IsFinal { get; set; }

    /// <summary>List of lineItemIds and quantities for capture/refund/cancellation.</summary>
    [JsonProperty("lineItemDetails")]
    public List<LineItemDetail>? LineItemDetails { get; set; }

    /// <summary>Object that holds all reference properties that are linked to this transaction</summary>
    [JsonProperty("operationReferences")]
    public OperationPaymentReferences? OperationReferences { get; set; }

    /// <summary>Object containing the details of the shipping of the order</summary>
    [JsonProperty("shipping")]
    public ShippingDetail? Shipping { get; set; }
}
