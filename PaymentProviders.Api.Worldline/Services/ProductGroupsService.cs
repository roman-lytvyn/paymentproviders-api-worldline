using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline.Services;

public sealed partial class ProductGroupsService
{
    private readonly WorldlineTransport _transport;

    internal ProductGroupsService(WorldlineTransport transport) => _transport = transport;

    /// <summary>Get product groups.</summary>
    public Task<WorldlineResponse<GetPaymentProductGroupsResponse>> GetProductGroupsAsync(ProductGroupsGetProductGroupsOptions? options = null, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ProductGroupsApi.GetProductGroups(WorldlineQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get product group.</summary>
    public Task<WorldlineResponse<PaymentProductGroup>> GetProductGroupAsync(string paymentProductGroupId, ProductGroupsGetProductGroupOptions? options = null, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ProductGroupsApi.GetProductGroup(paymentProductGroupId, WorldlineQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
