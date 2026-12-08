using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline.Services;

public sealed partial class PaymentLinksService
{
    private readonly WorldlineTransport _transport;

    internal PaymentLinksService(WorldlineTransport transport) => _transport = transport;

    /// <summary>Create payment link.</summary>
    public Task<WorldlineResponse<PaymentLinkResponse>> CreateAsync(CreatePaymentLinkRequest request, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentLinksApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get payment link by ID.</summary>
    public Task<WorldlineResponse<PaymentLinkResponse>> GetPaymentLinkByIdAsync(string paymentLinkId, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentLinksApi.GetPaymentLinkById(paymentLinkId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Cancel PaymentLink by ID.</summary>
    public Task<WorldlineResponse> CancelPaymentLinkByIdAsync(string paymentLinkId, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.PaymentLinksApi.CancelPaymentLinkById(paymentLinkId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Share the specified payment link to a customer.</summary>
    public Task<WorldlineResponse> ShareAsync(string paymentLinkId, SharePaymentLinkRequest request, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.PaymentLinksApi.Share(paymentLinkId, request, _transport.Headers(requestOptions), cancellationToken));
}
