using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentsReportResponse
{
    /// <summary>Pagination information for cursor-based pagination</summary>
    [JsonProperty("pagination")]
    public CursorPaginationInfo? Pagination { get; set; }

    /// <summary>List of payment summaries</summary>
    [JsonProperty("payments")]
    public List<PaymentSummary>? Payments { get; set; }
}
