using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline.Services;

public sealed partial class PrivacyPolicyService
{
    private readonly WorldlineTransport _transport;

    internal PrivacyPolicyService(WorldlineTransport transport) => _transport = transport;

    /// <summary>Get Privacy Policy.</summary>
    public Task<WorldlineResponse<GetPrivacyPolicyResponse>> GetPrivacyPolicyAsync(PrivacyPolicyGetPrivacyPolicyOptions? options = null, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PrivacyPolicyApi.GetPrivacyPolicy(WorldlineQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
