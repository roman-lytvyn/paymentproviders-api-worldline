using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class RefundRequest
{
    /// <summary>Object containing amount and ISO currency code attributes</summary>
    [JsonProperty("amountOfMoney")]
    public AmountOfMoney? AmountOfMoney { get; set; }

    /// <summary>The identifier of the capture that is used for partial refund. CaptureId is only necessary for Paypal/PostfinancePay multi-capture payments.</summary>
    [JsonProperty("captureId")]
    public string? CaptureId { get; set; }

    /// <summary>This property indicates whether this will be the final operation. The default value for this property is false.</summary>
    [JsonProperty("isFinal")]
    public bool? IsFinal { get; set; }

    /// <summary>List of lineItemIds and quantities for capture/refund/cancellation.</summary>
    [JsonProperty("lineItemDetails")]
    public List<LineItemDetail>? LineItemDetails { get; set; }

    /// <summary>Object containing the additional refund details for an Omnichannel merchant</summary>
    [JsonProperty("omnichannelRefundSpecificInput")]
    public OmnichannelRefundSpecificInput? OmnichannelRefundSpecificInput { get; set; }

    /// <summary>Object that holds all reference properties that are linked to this transaction</summary>
    [JsonProperty("operationReferences")]
    public OperationPaymentReferences? OperationReferences { get; set; }

    /// <summary>The reason for the refund. This will be available in our portal and reports for your information only. It will NOT appear in the consumer bank statement or yours.§</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>Object that holds all reference properties that are linked to this transaction. Deprecated for capture/refund : Use operationReferences instead.</summary>
    [JsonProperty("references")]
    public PaymentReferences? References { get; set; }

    /// <summary>Object containing the specific input details for refunds for redirection payment methods.</summary>
    [JsonProperty("refundRedirectPaymentMethodSpecificInput")]
    public RefundRedirectPaymentMethodSpecificInput? RefundRedirectPaymentMethodSpecificInput { get; set; }
}
