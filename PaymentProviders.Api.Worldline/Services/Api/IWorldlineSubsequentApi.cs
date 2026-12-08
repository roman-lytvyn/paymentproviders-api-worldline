using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using Refit;

namespace PaymentProviders.Api.Worldline.Services.Api;

internal interface IWorldlineSubsequentApi
{
    [Post("/payments/{paymentId}/subsequent")]
    Task<ApiResponse<SubsequentPaymentResponse>> SubsequentPayment(string paymentId, [Body] SubsequentPaymentRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
