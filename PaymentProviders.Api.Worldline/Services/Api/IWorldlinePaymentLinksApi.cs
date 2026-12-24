using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using Refit;

namespace PaymentProviders.Api.Worldline.Services.Api;

internal interface IWorldlinePaymentLinksApi
{
    [Post("/paymentlinks")]
    Task<ApiResponse<PaymentLinkResponse>> Create([Body] CreatePaymentLinkRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/paymentlinks/{paymentLinkId}")]
    Task<ApiResponse<PaymentLinkResponse>> GetPaymentLinkById(string paymentLinkId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/paymentlinks/{paymentLinkId}/cancel")]
    Task<ApiResponse<string>> CancelPaymentLinkById(string paymentLinkId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/paymentlinks/{paymentLinkId}/share")]
    Task<ApiResponse<string>> Share(string paymentLinkId, [Body] SharePaymentLinkRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
