using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using Refit;

namespace PaymentProviders.Api.Worldline.Services.Api;

internal interface IWorldlineProductGroupsApi
{
    [Get("/productgroups")]
    Task<ApiResponse<GetPaymentProductGroupsResponse>> GetProductGroups([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/productgroups/{paymentProductGroupId}")]
    Task<ApiResponse<PaymentProductGroup>> GetProductGroup(string paymentProductGroupId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
