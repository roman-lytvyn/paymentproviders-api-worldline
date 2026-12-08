using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline.Services;

public sealed partial class RefundsService
{
    private readonly WorldlineTransport _transport;

    internal RefundsService(WorldlineTransport transport) => _transport = transport;

    /// <summary>Get refunds of payment.</summary>
    public Task<WorldlineResponse<RefundsResponse>> GetAsync(string paymentId, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.Get(paymentId, _transport.Headers(requestOptions), cancellationToken));
}
