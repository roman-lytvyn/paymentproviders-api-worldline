using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using Refit;

namespace PaymentProviders.Api.Worldline.Services.Api;

internal interface IWorldlinePayoutsApi
{
    [Post("/payouts")]
    Task<ApiResponse<PayoutResponse>> Create([Body] CreatePayoutRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/payouts/{payoutId}")]
    Task<ApiResponse<PayoutResponse>> Get(string payoutId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
