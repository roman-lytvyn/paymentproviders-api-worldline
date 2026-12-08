using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline.Services;

public sealed partial class HostedCheckoutService
{
    private readonly WorldlineTransport _transport;

    internal HostedCheckoutService(WorldlineTransport transport) => _transport = transport;

    /// <summary>Create hosted checkout.</summary>
    public Task<WorldlineResponse<CreateHostedCheckoutResponse>> CreateAsync(CreateHostedCheckoutRequest request, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.HostedCheckoutApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get hosted checkout status.</summary>
    public Task<WorldlineResponse<GetHostedCheckoutResponse>> GetAsync(string hostedCheckoutId, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.HostedCheckoutApi.Get(hostedCheckoutId, _transport.Headers(requestOptions), cancellationToken));
}
