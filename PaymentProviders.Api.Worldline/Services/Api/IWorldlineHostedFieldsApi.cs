using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using Refit;

namespace PaymentProviders.Api.Worldline.Services.Api;

internal interface IWorldlineHostedFieldsApi
{
    [Post("/hostedfields/sessions")]
    Task<ApiResponse<CreateHostedFieldsSessionResponse>> Create([Body] CreateHostedFieldsSessionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/hostedfields/sessions/{sessionId}")]
    Task<ApiResponse<GetHostedFieldsSessionResponse>> Get(string sessionId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
