using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentLinkSpecificInput
{
    /// <summary>A note related to the created payment link.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The date after which the payment link will not be usable to complete the payment. The date sent cannot be more than 6 months in the future or a past date. It must also contain the UTC offset.</summary>
    [JsonProperty("expirationDate")]
    public string? ExpirationDate { get; set; }

    /// <summary>The payment link recipient name.</summary>
    [JsonProperty("recipientName")]
    public string? RecipientName { get; set; }
}
