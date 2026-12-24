using System.Collections.Generic;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline.Models;

/// <summary>Optional query parameters of <c>Products.GetProductDirectoryAsync</c>.</summary>
public class ProductsGetProductDirectoryOptions
{
    /// <summary>ISO 3166-1 alpha-2 country code</summary>
    public string? CountryCode { get; set; }

    /// <summary>Three-letter ISO currency code representing the currency of the transaction</summary>
    public string? CurrencyCode { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        WorldlineQuery.From(null)
            .Add("countryCode", CountryCode)
            .Add("currencyCode", CurrencyCode)
            .Values;
}
