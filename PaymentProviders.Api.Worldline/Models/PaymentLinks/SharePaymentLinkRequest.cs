using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class SharePaymentLinkRequest
{
    /// <summary>Specifies the communication channel for sharing the payment link.</summary>
    [JsonProperty("channel")]
    public string? Channel { get; set; }

    /// <summary>The locale code in language-country format following ISO 639-1 and ISO 3166-1 standards (e.g., fr-BE, en-US, de-DE).</summary>
    [JsonProperty("locale")]
    public string? Locale { get; set; }

    /// <summary>The email address of the recipient.</summary>
    [JsonProperty("recipient")]
    public string? Recipient { get; set; }
}
