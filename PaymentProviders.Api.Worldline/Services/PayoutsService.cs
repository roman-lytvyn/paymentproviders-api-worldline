using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline.Services;

public sealed partial class PayoutsService
{
    private readonly WorldlineTransport _transport;

    internal PayoutsService(WorldlineTransport transport) => _transport = transport;

    /// <summary>Create payout.</summary>
    public Task<WorldlineResponse<PayoutResponse>> CreateAsync(CreatePayoutRequest request, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayoutsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get payout.</summary>
    public Task<WorldlineResponse<PayoutResponse>> GetAsync(string payoutId, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayoutsApi.Get(payoutId, _transport.Headers(requestOptions), cancellationToken));
}
