using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProductFiltersHostedCheckout
{
    /// <summary>The payment product ids to be be excluded or restricted to from the payment products available for the payment. Note that you can add exclusions on top of the 'restrictTo' filter.</summary>
    [JsonProperty("exclude")]
    public PaymentProductFilter? Exclude { get; set; }

    /// <summary>The payment product ids to be be excluded or restricted to from the payment products available for the payment. Note that you can add exclusions on top of the 'restrictTo' filter.</summary>
    [JsonProperty("restrictTo")]
    public PaymentProductFilter? RestrictTo { get; set; }
}
