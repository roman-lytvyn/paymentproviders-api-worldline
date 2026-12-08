using System.Collections.Generic;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline.Models;

/// <summary>Optional query parameters of <c>Products.GetPaymentProductsAsync</c>.</summary>
public class ProductsGetPaymentProductsOptions
{
    /// <summary>ISO 3166-1 alpha-2 country code of the transaction</summary>
    public string? CountryCode { get; set; }

    /// <summary>Three-letter ISO currency code representing the currency for the amount</summary>
    public string? CurrencyCode { get; set; }

    /// <summary>Locale used in the GUI towards the consumer.</summary>
    public string? Locale { get; set; }

    /// <summary>Whole amount in cents (not containing any decimals)</summary>
    public long? Amount { get; set; }

    /// <summary>This allows you to filter payment products based on their support for recurring payments. true - return only payment products that support recurring payments, false - return all payment products that support one-time transactions. Payment products that support recurring products are usually also part of this list.</summary>
    public bool? IsRecurring { get; set; }

    /// <summary>Allows you to hide elements from the response, reducing the amount of data that needs to be returned to your client. Possible options are: fields - Do not return any data on fields of the payment product accountsOnFile - Do not return any accounts on file data translations - Do not return any label texts associated with the payment products productsWithoutFields - Do not return products that require any additional data to be captured productsWithoutInstructions - Do not return products that show instructions productsWithRedirects - Do not return products that require a redirect to a third party. Note that products that involve potential redirects related to 3D Secure authentication are not hidden</summary>
    public IEnumerable<string>? Hide { get; set; }

    /// <summary>This allows you to filter payment products based on the operation type. Allowed values: Authorization - The payment creation results in an authorization that is ready for capture. Final authorizations can't be reversed and need to be captured for the full amount within 7 days. Pre-authorization - The payment creation results in a pre-authorization that is ready for capture. Pre-authortizations can be reversed and can be captured within 30 days. The capture amount can be lower than the authorized amount. Sale - The payment creation results in an authorization that is already captured at the moment of approval. Payout - Payout service enables seamless direct money transfers to a chosen bank account.</summary>
    public string? OperationType { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        WorldlineQuery.From(null)
            .Add("countryCode", CountryCode)
            .Add("currencyCode", CurrencyCode)
            .Add("locale", Locale)
            .Add("amount", Amount)
            .Add("isRecurring", IsRecurring)
            .AddEach("hide", Hide)
            .Add("operationType", OperationType)
            .Values;
}
