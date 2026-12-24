using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class Feedbacks
{
    [JsonProperty("webhookUrl")]
    public string? WebhookUrl { get; set; }

    /// <summary>The list of the URLs where the webhook will be dispatched for all status change events related to this payment.</summary>
    [JsonProperty("webhooksUrls")]
    public List<string>? WebhooksUrls { get; set; }
}
