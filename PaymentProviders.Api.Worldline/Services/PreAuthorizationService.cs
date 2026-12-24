using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline.Services;

public sealed partial class PreAuthorizationService
{
    private readonly WorldlineTransport _transport;

    internal PreAuthorizationService(WorldlineTransport transport) => _transport = transport;

    /// <summary>Add market specific additional data to a payment prior to capture.</summary>
    public Task<WorldlineResponse<AddAuthorizationDetailsResponse>> AddAuthorizationDetailsAsync(string paymentId, UpdateAuthorizationAdditionalDataRequest request, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PreAuthorizationApi.AddAuthorizationDetails(paymentId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Increment authorization.</summary>
    public Task<WorldlineResponse<IncrementAuthorizationResponse>> IncrementAuthorizationAsync(string paymentId, IncrementAuthorizationRequest request, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PreAuthorizationApi.IncrementAuthorization(paymentId, request, _transport.Headers(requestOptions), cancellationToken));
}
