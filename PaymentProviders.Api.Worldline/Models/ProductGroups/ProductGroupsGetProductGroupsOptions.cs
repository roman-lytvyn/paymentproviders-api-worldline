using System.Collections.Generic;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline.Models;

/// <summary>Optional query parameters of <c>ProductGroups.GetProductGroupsAsync</c>.</summary>
public class ProductGroupsGetProductGroupsOptions
{
    /// <summary>ISO 3166-1 alpha-2 country code of the transaction</summary>
    public string? CountryCode { get; set; }

    /// <summary>Three-letter ISO currency code representing the currency for the amount</summary>
    public string? CurrencyCode { get; set; }

    public string? Locale { get; set; }

    /// <summary>Whole amount in cents (not containing any decimals)</summary>
    public long? Amount { get; set; }

    /// <summary>This allows you to filter payment products based on their support for recurring payments. true - return only payment products that support recurring payments, false - return all payment products that support one-time transactions. Payment products that support recurring products are usually also part of this list.</summary>
    public bool? IsRecurring { get; set; }

    /// <summary>Allows you to hide elements from the response, reducing the amount of data that needs to be returned to your client. Possible options are: fields - Do not return any data on fields of the payment product accountsOnFile - Do not return any accounts on file data translations - Do not return any label texts associated with the payment products productsWithoutFields - Do not return products that require any additional data to be captured productsWithoutInstructions - Do not return products that show instructions productsWithRedirects - Do not return products that require a redirect to a third party. Note that products that involve potential redirects related to 3D Secure authentication are not hidden</summary>
    public IEnumerable<string>? Hide { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        WorldlineQuery.From(null)
            .Add("countryCode", CountryCode)
            .Add("currencyCode", CurrencyCode)
            .Add("locale", Locale)
            .Add("amount", Amount)
            .Add("isRecurring", IsRecurring)
            .AddEach("hide", Hide)
            .Values;
}
