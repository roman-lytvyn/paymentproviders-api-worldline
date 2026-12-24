using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline.Services;

public sealed partial class SessionsService
{
    private readonly WorldlineTransport _transport;

    internal SessionsService(WorldlineTransport transport) => _transport = transport;

    /// <summary>Create session.</summary>
    public Task<WorldlineResponse<SessionResponse>> CreateAsync(SessionRequest request, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SessionsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));
}
