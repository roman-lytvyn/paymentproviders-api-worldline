using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using Refit;

namespace PaymentProviders.Api.Worldline.Services.Api;

internal interface IWorldlineSessionsApi
{
    [Post("/sessions")]
    Task<ApiResponse<SessionResponse>> Create([Body] SessionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
