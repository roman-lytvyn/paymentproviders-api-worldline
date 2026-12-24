using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline.Services;

public sealed partial class HostedTokenizationService
{
    private readonly WorldlineTransport _transport;

    internal HostedTokenizationService(WorldlineTransport transport) => _transport = transport;

    /// <summary>Create hosted tokenization session.</summary>
    public Task<WorldlineResponse<CreateHostedTokenizationResponse>> CreateAsync(CreateHostedTokenizationRequest request, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.HostedTokenizationApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get hosted tokenization session.</summary>
    public Task<WorldlineResponse<GetHostedTokenizationResponse>> GetAsync(string hostedTokenizationId, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.HostedTokenizationApi.Get(hostedTokenizationId, _transport.Headers(requestOptions), cancellationToken));
}
