using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Worldline.Models;
using Refit;

namespace PaymentProviders.Api.Worldline.Services.Api;

internal interface IWorldlineCompleteApi
{
    [Post("/payments/{paymentId}/complete")]
    Task<ApiResponse<CompletePaymentResponse>> CompletePayment(string paymentId, [Body] CompletePaymentRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
