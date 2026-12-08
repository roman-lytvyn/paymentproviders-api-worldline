using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using Refit;

namespace PaymentProviders.Api.Worldline.Services.Api;

internal interface IWorldlineHostedTokenizationApi
{
    [Post("/hostedtokenizations")]
    Task<ApiResponse<CreateHostedTokenizationResponse>> Create([Body] CreateHostedTokenizationRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/hostedtokenizations/{hostedTokenizationId}")]
    Task<ApiResponse<GetHostedTokenizationResponse>> Get(string hostedTokenizationId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
