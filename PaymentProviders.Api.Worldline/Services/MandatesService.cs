using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline.Services;

public sealed partial class MandatesService
{
    private readonly WorldlineTransport _transport;

    internal MandatesService(WorldlineTransport transport) => _transport = transport;

    /// <summary>Create mandate.</summary>
    public Task<WorldlineResponse<CreateMandateResponse>> CreateAsync(CreateMandateRequest request, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MandatesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get mandate.</summary>
    public Task<WorldlineResponse<GetMandateResponse>> GetAsync(string uniqueMandateReference, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MandatesApi.Get(uniqueMandateReference, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Block mandate.</summary>
    public Task<WorldlineResponse<GetMandateResponse>> BlockAsync(string uniqueMandateReference, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MandatesApi.Block(uniqueMandateReference, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Revoke mandate.</summary>
    public Task<WorldlineResponse<GetMandateResponse>> RevokeAsync(string uniqueMandateReference, RevokeMandateRequest request, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MandatesApi.Revoke(uniqueMandateReference, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Unblock mandate.</summary>
    public Task<WorldlineResponse<GetMandateResponse>> UnblockAsync(string uniqueMandateReference, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MandatesApi.Unblock(uniqueMandateReference, _transport.Headers(requestOptions), cancellationToken));
}
