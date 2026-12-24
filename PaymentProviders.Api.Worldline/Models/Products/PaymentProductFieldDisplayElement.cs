using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProductFieldDisplayElement
{
    /// <summary>The ID of the display element.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The label of the display element.</summary>
    [JsonProperty("label")]
    public string? Label { get; set; }

    /// <summary>The type of the display element. Indicates how the value should be presented. Possible values are: STRING - as plain text CURRENCY - as an amount in cents displayed with a decimal separator and the currency of the payment PERCENTAGE - as a number with a percentage sign INTEGER - as an integer URI - as a link</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>the value of the display element.</summary>
    [JsonProperty("value")]
    public string? Value { get; set; }
}
