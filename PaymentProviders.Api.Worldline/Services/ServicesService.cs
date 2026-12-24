using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline.Services;

public sealed partial class ServicesService
{
    private readonly WorldlineTransport _transport;

    internal ServicesService(WorldlineTransport transport) => _transport = transport;

    /// <summary>Get currency conversion quote.</summary>
    public Task<WorldlineResponse<CurrencyConversionResponse>> GetDccRateInquiryAsync(CurrencyConversionRequest request, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ServicesApi.GetDccRateInquiry(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get IIN details.</summary>
    public Task<WorldlineResponse<GetIINDetailsResponse>> GetIINDetailsAsync(GetIINDetailsRequest request, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ServicesApi.GetIINDetails(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Surcharge Calculation.</summary>
    public Task<WorldlineResponse<CalculateSurchargeResponse>> SurchargeCalculationAsync(CalculateSurchargeRequest request, WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ServicesApi.SurchargeCalculation(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Test connection.</summary>
    public Task<WorldlineResponse<TestConnection>> TestConnectionAsync(WorldlineRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ServicesApi.TestConnection(_transport.Headers(requestOptions), cancellationToken));
}
