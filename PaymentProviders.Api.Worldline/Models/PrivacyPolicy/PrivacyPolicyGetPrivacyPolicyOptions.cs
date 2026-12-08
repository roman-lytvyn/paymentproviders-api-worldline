using System.Collections.Generic;
using PaymentProviders.Api.Worldline.Transport;

namespace PaymentProviders.Api.Worldline.Models;

/// <summary>Optional query parameters of <c>PrivacyPolicy.GetPrivacyPolicyAsync</c>.</summary>
public class PrivacyPolicyGetPrivacyPolicyOptions
{
    /// <summary>Locale in which the privacy policy will be returned.</summary>
    public string? Locale { get; set; }

    /// <summary>ID of the specific payment product for which you wish to retrieve the privacy policy. When none is provided you will receive a complete policy for all the payment methods available for the specified merchantId.</summary>
    public long? PaymentProductId { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        WorldlineQuery.From(null)
            .Add("locale", Locale)
            .Add("paymentProductId", PaymentProductId)
            .Values;
}
