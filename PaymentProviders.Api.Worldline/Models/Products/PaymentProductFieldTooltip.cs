using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProductFieldTooltip
{
    [JsonProperty("image")]
    public string? Image { get; set; }

    /// <summary>A text explaining the field in more detail. This is meant to be used for displaying to the customer.</summary>
    [JsonProperty("label")]
    public string? Label { get; set; }
}
