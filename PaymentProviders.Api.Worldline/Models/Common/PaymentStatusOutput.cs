using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentStatusOutput
{
    /// <summary>This field contains the set of errors encountered during the process.</summary>
    [JsonProperty("errors")]
    public List<APIError>? Errors { get; set; }

    /// <summary>Indicates if the transaction has been authorized</summary>
    [JsonProperty("isAuthorized")]
    public bool? IsAuthorized { get; set; }

    /// <summary>Flag indicating if the payment can be cancelled</summary>
    [JsonProperty("isCancellable")]
    public bool? IsCancellable { get; set; }

    /// <summary>This is a flag indicating whether the payment can be refunded.</summary>
    [JsonProperty("isRefundable")]
    public bool? IsRefundable { get; set; }

    /// <summary>Highlevel status of the payment, payout or refund.</summary>
    [JsonProperty("statusCategory")]
    public string? StatusCategory { get; set; }

    /// <summary>Numeric status code of the legacy API. The value can also be found in the BackOffice and in report files.</summary>
    [JsonProperty("statusCode")]
    public long? StatusCode { get; set; }

    /// <summary>Timestamp of the latest status change</summary>
    [JsonProperty("statusCodeChangeDateTime")]
    public string? StatusCodeChangeDateTime { get; set; }
}
