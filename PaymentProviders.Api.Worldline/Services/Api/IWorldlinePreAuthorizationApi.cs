using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using Refit;

namespace PaymentProviders.Api.Worldline.Services.Api;

internal interface IWorldlinePreAuthorizationApi
{
    [Post("/payments/{paymentId}/authorization-additional-data")]
    Task<ApiResponse<AddAuthorizationDetailsResponse>> AddAuthorizationDetails(string paymentId, [Body] UpdateAuthorizationAdditionalDataRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/payments/{paymentId}/increment-authorization")]
    Task<ApiResponse<IncrementAuthorizationResponse>> IncrementAuthorization(string paymentId, [Body] IncrementAuthorizationRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
