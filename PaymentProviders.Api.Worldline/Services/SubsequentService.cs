using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline.Services;

public sealed partial class SubsequentService
{
    private readonly WorldlineTransport _transport;

    internal SubsequentService(WorldlineTransport transport) => _transport = transport;

    /// <summary>Subsequent payment.</summary>
    public Task<WorldlineResponse<SubsequentPaymentResponse>> SubsequentPaymentAsync(string paymentId, SubsequentPaymentRequest request, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubsequentApi.SubsequentPayment(paymentId, request, _transport.Headers(requestOptions), cancellationToken));
}
