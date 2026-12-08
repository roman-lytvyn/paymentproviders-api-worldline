using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using Refit;

namespace PaymentProviders.Api.Worldline.Services.Api;

internal interface IWorldlineWebhooksApi
{
    [Post("/webhooks/sendtest")]
    Task<ApiResponse<string>> SendTestWebhook([Body] SendTestRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/webhooks/validateCredentials")]
    Task<ApiResponse<ValidateCredentialsResponse>> ValidateWebhookCredentials([Body] ValidateCredentialsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
