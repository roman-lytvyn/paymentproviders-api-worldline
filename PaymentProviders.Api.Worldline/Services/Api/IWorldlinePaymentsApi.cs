using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using Refit;

namespace PaymentProviders.Api.Worldline.Services.Api;

internal interface IWorldlinePaymentsApi
{
    [Post("/payments")]
    Task<ApiResponse<CreatePaymentResponse>> Create([Body] CreatePaymentRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/payments/{paymentId}")]
    Task<ApiResponse<PaymentResponse>> Get(string paymentId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/payments/{paymentId}/cancel")]
    Task<ApiResponse<CancelPaymentResponse>> Cancel(string paymentId, [Body] CancelPaymentRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/payments/{paymentId}/capture")]
    Task<ApiResponse<CaptureResponse>> Capture(string paymentId, [Body] CapturePaymentRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/payments/{paymentId}/details")]
    Task<ApiResponse<PaymentDetailsResponse>> GetPaymentDetails(string paymentId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/payments/{paymentId}/refund")]
    Task<ApiResponse<RefundResponse>> Refund(string paymentId, [Body] RefundRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
