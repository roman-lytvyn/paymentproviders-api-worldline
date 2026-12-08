using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using Refit;

namespace PaymentProviders.Api.Worldline.Services.Api;

internal interface IWorldlineCofSeriesApi
{
    [Post("/tokens/importCofSeries")]
    Task<ApiResponse<ImportCofSeriesResponse>> ImportCofSeries([Body] ImportCofSeriesRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
