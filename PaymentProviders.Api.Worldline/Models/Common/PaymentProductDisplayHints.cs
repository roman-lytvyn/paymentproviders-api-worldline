using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProductDisplayHints
{
    /// <summary>Determines the order in which the payment products and groups should be shown (sorted ascending)</summary>
    [JsonProperty("displayOrder")]
    public long? DisplayOrder { get; set; }

    /// <summary>Name of the payment product or group based on the locale that was included in the request</summary>
    [JsonProperty("label")]
    public string? Label { get; set; }

    /// <summary>Partial URL that you can reference for the image of this payment product. You can use our server-side resize functionality by appending '?size={{width}}x{{height}}' to the full URL, where width and height are specified in pixels. The resized image will always keep its correct aspect ratio.</summary>
    [JsonProperty("logo")]
    public string? Logo { get; set; }
}
