using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using Refit;

namespace PaymentProviders.Api.Worldline.Services.Api;

internal interface IWorldlineServicesApi
{
    [Post("/services/dccrate")]
    Task<ApiResponse<CurrencyConversionResponse>> GetDccRateInquiry([Body] CurrencyConversionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/services/getIINdetails")]
    Task<ApiResponse<GetIINDetailsResponse>> GetIINDetails([Body] GetIINDetailsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/services/surchargecalculation")]
    Task<ApiResponse<CalculateSurchargeResponse>> SurchargeCalculation([Body] CalculateSurchargeRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/services/testconnection")]
    Task<ApiResponse<TestConnection>> TestConnection([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
