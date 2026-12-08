using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class GetPrivacyPolicyResponse
{
    /// <summary>HTML content to be displayed to the user.</summary>
    [JsonProperty("htmlContent")]
    public string? HtmlContent { get; set; }
}
