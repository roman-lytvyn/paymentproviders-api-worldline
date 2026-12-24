using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline.Services;

public sealed partial class HostedFieldsService
{
    private readonly WorldlineTransport _transport;

    internal HostedFieldsService(WorldlineTransport transport) => _transport = transport;

    /// <summary>Create hosted fields session.</summary>
    public Task<WorldlineResponse<CreateHostedFieldsSessionResponse>> CreateAsync(CreateHostedFieldsSessionRequest request, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.HostedFieldsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get hosted fields session.</summary>
    public Task<WorldlineResponse<GetHostedFieldsSessionResponse>> GetAsync(string sessionId, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.HostedFieldsApi.Get(sessionId, _transport.Headers(requestOptions), cancellationToken));
}
