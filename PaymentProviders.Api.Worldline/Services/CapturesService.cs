using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline.Services;

public sealed partial class CapturesService
{
    private readonly WorldlineTransport _transport;

    internal CapturesService(WorldlineTransport transport) => _transport = transport;

    /// <summary>Get captures of payment.</summary>
    public Task<WorldlineResponse<CapturesResponse>> GetAsync(string paymentId, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CapturesApi.Get(paymentId, _transport.Headers(requestOptions), cancellationToken));
}
