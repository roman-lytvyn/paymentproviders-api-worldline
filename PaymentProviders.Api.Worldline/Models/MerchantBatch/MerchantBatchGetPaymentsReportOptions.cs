using System.Collections.Generic;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline.Models;

/// <summary>Optional query parameters of <c>MerchantBatch.GetPaymentsReportAsync</c>.</summary>
public class MerchantBatchGetPaymentsReportOptions
{
    /// <summary>Opaque cursor for pagination. Omit for the first page, use value from previous response for subsequent pages.</summary>
    public string? Cursor { get; set; }

    /// <summary>Maximum number of items to return per page.</summary>
    public long? Limit { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        WorldlineQuery.From(null)
            .Add("cursor", Cursor)
            .Add("limit", Limit)
            .Values;
}
