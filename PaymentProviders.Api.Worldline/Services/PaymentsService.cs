using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline.Services;

public sealed partial class PaymentsService
{
    private readonly WorldlineTransport _transport;

    internal PaymentsService(WorldlineTransport transport) => _transport = transport;

    /// <summary>Create payment.</summary>
    public Task<WorldlineResponse<CreatePaymentResponse>> CreateAsync(CreatePaymentRequest request, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get payment.</summary>
    public Task<WorldlineResponse<PaymentResponse>> GetAsync(string paymentId, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.Get(paymentId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Cancel payment.</summary>
    public Task<WorldlineResponse<CancelPaymentResponse>> CancelAsync(string paymentId, CancelPaymentRequest request, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.Cancel(paymentId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Capture payment.</summary>
    public Task<WorldlineResponse<CaptureResponse>> CaptureAsync(string paymentId, CapturePaymentRequest request, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.Capture(paymentId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get payment details.</summary>
    public Task<WorldlineResponse<PaymentDetailsResponse>> GetPaymentDetailsAsync(string paymentId, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.GetPaymentDetails(paymentId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Refund payment.</summary>
    public Task<WorldlineResponse<RefundResponse>> RefundAsync(string paymentId, RefundRequest request, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.Refund(paymentId, request, _transport.Headers(requestOptions), cancellationToken));
}
