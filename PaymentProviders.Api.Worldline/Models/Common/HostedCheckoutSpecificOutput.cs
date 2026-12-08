using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class HostedCheckoutSpecificOutput
{
    /// <summary>The ID of the Hosted Checkout Session in which the payment was made.</summary>
    [JsonProperty("hostedCheckoutId")]
    public string? HostedCheckoutId { get; set; }

    /// <summary>You can force the use of a custom template by specifying it in the variant field. This allows you to test out the effect of certain changes to your payment pages in a controlled manner. Please note that you need to specify the filename of the template or customization.</summary>
    [JsonProperty("variant")]
    public string? Variant { get; set; }
}
