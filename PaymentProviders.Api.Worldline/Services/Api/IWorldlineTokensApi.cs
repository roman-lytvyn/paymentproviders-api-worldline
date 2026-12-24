using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using Refit;

namespace PaymentProviders.Api.Worldline.Services.Api;

internal interface IWorldlineTokensApi
{
    [Post("/tokens")]
    Task<ApiResponse<CreatedTokenResponse>> Create([Body] CreateTokenRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/tokens/{tokenId}")]
    Task<ApiResponse<TokenResponse>> Get(string tokenId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/tokens/{tokenId}")]
    Task<ApiResponse<string>> Delete(string tokenId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
