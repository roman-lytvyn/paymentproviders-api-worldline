using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using Refit;

namespace PaymentProviders.Api.Worldline.Services.Api;

internal interface IWorldlineMerchantBatchApi
{
    [Post("/merchant-batches")]
    Task<ApiResponse<SubmitBatchResponse>> SubmitBatch([Body] SubmitBatchRequestBody request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/merchant-batches/{merchantBatchReference}")]
    Task<ApiResponse<GetBatchStatusResponse>> GetBatchStatus(string merchantBatchReference, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/merchant-batches/{merchantBatchReference}/process")]
    Task<ApiResponse<string>> ProcessBatch(string merchantBatchReference, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/merchant-batches/{merchantBatchReference}/reports/payments")]
    Task<ApiResponse<PaymentsReportResponse>> GetPaymentsReport(string merchantBatchReference, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
