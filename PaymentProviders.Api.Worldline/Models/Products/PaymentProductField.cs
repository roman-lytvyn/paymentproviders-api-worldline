using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProductField
{
    /// <summary>Object containing data restrictions that apply to this field, like minimum and/or maximum length</summary>
    [JsonProperty("dataRestrictions")]
    public PaymentProductFieldDataRestrictions? DataRestrictions { get; set; }

    /// <summary>Object containing display hints for this field, like the order, mask, preferred keyboard</summary>
    [JsonProperty("displayHints")]
    public PaymentProductFieldDisplayHints? DisplayHints { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }
}
