using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class SubmitBatchRequestBody
{
    /// <summary>Array of cancel payment requests to be submitted in batch.</summary>
    [JsonProperty("cancelPayments")]
    public List<CancelPaymentBatchRequest>? CancelPayments { get; set; }

    /// <summary>Array of capture payment requests to be submitted in batch.</summary>
    [JsonProperty("capturePayments")]
    public List<CapturePaymentBatchRequest>? CapturePayments { get; set; }

    /// <summary>An array containing multiple payment link generation requests that will be processed as a batch. Each item represents an individual payment link to be created.</summary>
    [JsonProperty("createPaymentLinks")]
    public List<CreatePaymentLinkRequest>? CreatePaymentLinks { get; set; }

    /// <summary>Array of payment creation requests to be submitted in batch.</summary>
    [JsonProperty("createPayments")]
    public List<CreatePaymentRequest>? CreatePayments { get; set; }

    /// <summary>Array of payout creation requests to be submitted in batch.</summary>
    [JsonProperty("createPayouts")]
    public List<CreatePayoutRequest>? CreatePayouts { get; set; }

    /// <summary>Type of operation, including the merchant batch reference and the total count of items in the batch</summary>
    [JsonProperty("header")]
    public BatchMetadata? Header { get; set; }

    /// <summary>Array of refund payment requests to be submitted in batch.</summary>
    [JsonProperty("refundPayments")]
    public List<RefundPaymentBatchRequest>? RefundPayments { get; set; }

    /// <summary>Array of subsequent payment requests to be submitted in batch.</summary>
    [JsonProperty("subsequentPayments")]
    public List<SubsequentPaymentBatchRequest>? SubsequentPayments { get; set; }
}
