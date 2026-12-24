using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline.Services;

public sealed partial class WebhooksService
{
    private readonly WorldlineTransport _transport;

    internal WebhooksService(WorldlineTransport transport) => _transport = transport;

    /// <summary>Send test.</summary>
    public Task<WorldlineResponse> SendTestWebhookAsync(SendTestRequest request, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.WebhooksApi.SendTestWebhook(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Validate credentials.</summary>
    public Task<WorldlineResponse<ValidateCredentialsResponse>> ValidateWebhookCredentialsAsync(ValidateCredentialsRequest request, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.ValidateWebhookCredentials(request, _transport.Headers(requestOptions), cancellationToken));
}
