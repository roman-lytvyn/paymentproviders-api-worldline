using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using Refit;

namespace PaymentProviders.Api.Worldline.Services.Api;

internal interface IWorldlineMandatesApi
{
    [Post("/mandates")]
    Task<ApiResponse<CreateMandateResponse>> Create([Body] CreateMandateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/mandates/{uniqueMandateReference}")]
    Task<ApiResponse<GetMandateResponse>> Get(string uniqueMandateReference, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/mandates/{uniqueMandateReference}/block")]
    Task<ApiResponse<GetMandateResponse>> Block(string uniqueMandateReference, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/mandates/{uniqueMandateReference}/revoke")]
    Task<ApiResponse<GetMandateResponse>> Revoke(string uniqueMandateReference, [Body] RevokeMandateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/mandates/{uniqueMandateReference}/unblock")]
    Task<ApiResponse<GetMandateResponse>> Unblock(string uniqueMandateReference, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
