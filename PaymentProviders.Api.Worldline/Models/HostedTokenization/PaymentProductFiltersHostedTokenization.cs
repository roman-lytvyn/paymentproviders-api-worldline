using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProductFiltersHostedTokenization
{
    /// <summary>The payment product ids to be be excluded or restricted to from the payment products available for the payment. Note that you can add exclusions on top of the 'restrictTo' filter.</summary>
    [JsonProperty("exclude")]
    public PaymentProductFilterHostedTokenization? Exclude { get; set; }

    /// <summary>The payment product ids to be be excluded or restricted to from the payment products available for the payment. Note that you can add exclusions on top of the 'restrictTo' filter.</summary>
    [JsonProperty("restrictTo")]
    public PaymentProductFilterHostedTokenization? RestrictTo { get; set; }
}
