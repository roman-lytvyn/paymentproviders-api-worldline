using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using Refit;

namespace PaymentProviders.Api.Worldline.Services.Api;

internal interface IWorldlineProductsApi
{
    [Get("/products")]
    Task<ApiResponse<GetPaymentProductsResponse>> GetPaymentProducts([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/products/{paymentProductId}")]
    Task<ApiResponse<PaymentProduct>> GetPaymentProduct(string paymentProductId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/products/{paymentProductId}/directory")]
    Task<ApiResponse<ProductDirectory>> GetProductDirectory(string paymentProductId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/products/{paymentProductId}/networks")]
    Task<ApiResponse<PaymentProductNetworksResponse>> GetPaymentProductNetworks(string paymentProductId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/products/{paymentProductId}/sessions")]
    Task<ApiResponse<PaymentProductSessionResponse>> CreatePaymentProductSession(string paymentProductId, [Body] PaymentProductSessionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
