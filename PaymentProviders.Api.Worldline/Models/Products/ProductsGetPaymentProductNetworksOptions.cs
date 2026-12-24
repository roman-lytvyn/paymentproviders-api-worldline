using System.Collections.Generic;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline.Models;

/// <summary>Optional query parameters of <c>Products.GetPaymentProductNetworksAsync</c>.</summary>
public class ProductsGetPaymentProductNetworksOptions
{
    /// <summary>ISO 3166-1 alpha-2 country code</summary>
    public string? CountryCode { get; set; }

    /// <summary>Three-letter ISO currency code representing the currency for the amount</summary>
    public string? CurrencyCode { get; set; }

    /// <summary>Amount in cents and always having 2 decimals</summary>
    public long? Amount { get; set; }

    /// <summary>This allows you to filter networks based on their support for recurring or not true false</summary>
    public bool? IsRecurring { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        WorldlineQuery.From(null)
            .Add("countryCode", CountryCode)
            .Add("currencyCode", CurrencyCode)
            .Add("amount", Amount)
            .Add("isRecurring", IsRecurring)
            .Values;
}
