using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using Refit;

namespace PaymentProviders.Api.Worldline.Services.Api;

internal interface IWorldlinePrivacyPolicyApi
{
    [Get("/services/privacypolicy")]
    Task<ApiResponse<GetPrivacyPolicyResponse>> GetPrivacyPolicy([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
