using System.Collections.Generic;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline.Models;

/// <summary>Optional query parameters of <c>Tokenization.GetCardDataByPaymentsAsync</c>.</summary>
public class TokenizationGetCardDataByPaymentsOptions
{
    /// <summary>This object contains the details for detokenizing a payment token.</summary>
    public IEnumerable<string>? Payments { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        WorldlineQuery.From(null)
            .AddEach("payments", Payments)
            .Values;
}
