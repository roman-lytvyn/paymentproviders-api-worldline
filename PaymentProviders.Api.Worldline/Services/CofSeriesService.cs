using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline.Services;

public sealed partial class CofSeriesService
{
    private readonly WorldlineTransport _transport;

    internal CofSeriesService(WorldlineTransport transport) => _transport = transport;

    /// <summary>Imports the COF Series token.</summary>
    public Task<WorldlineResponse<ImportCofSeriesResponse>> ImportCofSeriesAsync(ImportCofSeriesRequest request, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CofSeriesApi.ImportCofSeries(request, _transport.Headers(requestOptions), cancellationToken));
}
