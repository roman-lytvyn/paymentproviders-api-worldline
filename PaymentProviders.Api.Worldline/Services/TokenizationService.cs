using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline.Services;

public sealed partial class TokenizationService
{
    private readonly WorldlineTransport _transport;

    internal TokenizationService(WorldlineTransport transport) => _transport = transport;

    /// <summary>Sign certificate.</summary>
    public Task<WorldlineResponse<CreateCertificateResponse>> CreateCertificateAsync(CsrRequest request, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TokenizationApi.CreateCertificate(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get sensitive card details by card payment identifiers.</summary>
    public Task<WorldlineResponse<DetokenizationResponse>> GetCardDataByPaymentsAsync(TokenizationGetCardDataByPaymentsOptions? options = null, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TokenizationApi.GetCardDataByPayments(WorldlineQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get sensitive card details by card alias tokens.</summary>
    public Task<WorldlineResponse<DetokenizationResponse>> GetCardDataByTokensAsync(TokenizationGetCardDataByTokensOptions? options = null, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TokenizationApi.GetCardDataByTokens(WorldlineQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
