using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using Refit;

namespace PaymentProviders.Api.Worldline.Services.Api;

internal interface IWorldlineHostedCheckoutApi
{
    [Post("/hostedcheckouts")]
    Task<ApiResponse<CreateHostedCheckoutResponse>> Create([Body] CreateHostedCheckoutRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/hostedcheckouts/{hostedCheckoutId}")]
    Task<ApiResponse<GetHostedCheckoutResponse>> Get(string hostedCheckoutId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
