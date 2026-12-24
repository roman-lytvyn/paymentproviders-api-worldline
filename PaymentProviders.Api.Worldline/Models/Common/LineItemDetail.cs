using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class LineItemDetail
{
    /// <summary>Amount in the smallest currency unit, i.e.: EUR is a 2-decimals currency, the value 1234 will result in EUR 12.34 KWD is a 3-decimals currency, the value 1234 will result in KWD 1.234 JPY is a zero-decimal currency, the value 1234 will result in JPY 1234</summary>
    [JsonProperty("discountAmount")]
    public long? DiscountAmount { get; set; }

    /// <summary>The unique ID for each line item.</summary>
    [JsonProperty("lineItemId")]
    public string? LineItemId { get; set; }

    /// <summary>Quantity of the units being purchased, should be greater than zero Note: Must not be all spaces or all zeros</summary>
    [JsonProperty("quantity")]
    public long? Quantity { get; set; }
}
