using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class SendTestRequest
{
    /// <summary>Url to which the dummy webhook would be sent. If the parameter is not sent, It will be sent as default to the webhook url configured in the backoffice.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }
}
