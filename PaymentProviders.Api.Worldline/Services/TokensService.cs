using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline.Services;

public sealed partial class TokensService
{
    private readonly WorldlineTransport _transport;

    internal TokensService(WorldlineTransport transport) => _transport = transport;

    /// <summary>Create token.</summary>
    public Task<WorldlineResponse<CreatedTokenResponse>> CreateAsync(CreateTokenRequest request, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TokensApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get token.</summary>
    public Task<WorldlineResponse<TokenResponse>> GetAsync(string tokenId, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TokensApi.Get(tokenId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Delete token.</summary>
    public Task<WorldlineResponse> DeleteAsync(string tokenId, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.TokensApi.Delete(tokenId, _transport.Headers(requestOptions), cancellationToken));
}
