using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using Refit;

namespace PaymentProviders.Api.Worldline.Services.Api;

internal interface IWorldlineCapturesApi
{
    [Get("/payments/{paymentId}/captures")]
    Task<ApiResponse<CapturesResponse>> Get(string paymentId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
