using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline.Services;

public sealed partial class MerchantBatchService
{
    private readonly WorldlineTransport _transport;

    internal MerchantBatchService(WorldlineTransport transport) => _transport = transport;

    /// <summary>Submit batch.</summary>
    public Task<WorldlineResponse<SubmitBatchResponse>> SubmitBatchAsync(SubmitBatchRequestBody request, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantBatchApi.SubmitBatch(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get batch status.</summary>
    public Task<WorldlineResponse<GetBatchStatusResponse>> GetBatchStatusAsync(string merchantBatchReference, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantBatchApi.GetBatchStatus(merchantBatchReference, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Process batch transactions.</summary>
    public Task<WorldlineResponse> ProcessBatchAsync(string merchantBatchReference, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.MerchantBatchApi.ProcessBatch(merchantBatchReference, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get payments report.</summary>
    public Task<WorldlineResponse<PaymentsReportResponse>> GetPaymentsReportAsync(string merchantBatchReference, MerchantBatchGetPaymentsReportOptions? options = null, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantBatchApi.GetPaymentsReport(merchantBatchReference, WorldlineQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
