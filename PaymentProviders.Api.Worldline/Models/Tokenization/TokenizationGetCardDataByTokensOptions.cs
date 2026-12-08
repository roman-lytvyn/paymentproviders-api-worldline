using System.Collections.Generic;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline.Models;

/// <summary>Optional query parameters of <c>Tokenization.GetCardDataByTokensAsync</c>.</summary>
public class TokenizationGetCardDataByTokensOptions
{
    /// <summary>This object contains the details for detokenizing a payment token.</summary>
    public IEnumerable<string>? Tokens { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        WorldlineQuery.From(null)
            .AddEach("tokens", Tokens)
            .Values;
}
