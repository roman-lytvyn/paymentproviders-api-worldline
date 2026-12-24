using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline.Services;

public sealed partial class CompleteService
{
    private readonly WorldlineTransport _transport;

    internal CompleteService(WorldlineTransport transport) => _transport = transport;

    /// <summary>Complete payment.</summary>
    public Task<WorldlineResponse<CompletePaymentResponse>> CompletePaymentAsync(string paymentId, CompletePaymentRequest request, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CompleteApi.CompletePayment(paymentId, request, _transport.Headers(requestOptions), cancellationToken));
}
