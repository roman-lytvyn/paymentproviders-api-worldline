using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using Refit;

namespace PaymentProviders.Api.Worldline.Services.Api;

internal interface IWorldlineTokenizationApi
{
    [Post("/detokenize/csr")]
    Task<ApiResponse<CreateCertificateResponse>> CreateCertificate([Body] CsrRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/detokenize/payments")]
    Task<ApiResponse<DetokenizationResponse>> GetCardDataByPayments([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/detokenize/tokens")]
    Task<ApiResponse<DetokenizationResponse>> GetCardDataByTokens([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
