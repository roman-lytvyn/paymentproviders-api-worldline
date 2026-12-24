using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline.Services;

public sealed partial class ProductsService
{
    private readonly WorldlineTransport _transport;

    internal ProductsService(WorldlineTransport transport) => _transport = transport;

    /// <summary>Get payment products.</summary>
    public Task<WorldlineResponse<GetPaymentProductsResponse>> GetPaymentProductsAsync(ProductsGetPaymentProductsOptions? options = null, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ProductsApi.GetPaymentProducts(WorldlineQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get payment product.</summary>
    public Task<WorldlineResponse<PaymentProduct>> GetPaymentProductAsync(string paymentProductId, ProductsGetPaymentProductOptions? options = null, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ProductsApi.GetPaymentProduct(paymentProductId, WorldlineQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get payment product directory.</summary>
    public Task<WorldlineResponse<ProductDirectory>> GetProductDirectoryAsync(string paymentProductId, ProductsGetProductDirectoryOptions? options = null, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ProductsApi.GetProductDirectory(paymentProductId, WorldlineQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get payment product networks.</summary>
    public Task<WorldlineResponse<PaymentProductNetworksResponse>> GetPaymentProductNetworksAsync(string paymentProductId, ProductsGetPaymentProductNetworksOptions? options = null, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ProductsApi.GetPaymentProductNetworks(paymentProductId, WorldlineQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create a session for a payment product.</summary>
    public Task<WorldlineResponse<PaymentProductSessionResponse>> CreatePaymentProductSessionAsync(string paymentProductId, PaymentProductSessionRequest request, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ProductsApi.CreatePaymentProductSession(paymentProductId, request, _transport.Headers(requestOptions), cancellationToken));
}
