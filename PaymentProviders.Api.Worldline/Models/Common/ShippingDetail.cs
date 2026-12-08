using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class ShippingDetail
{
    /// <summary>Amount in the smallest currency unit, i.e.: EUR is a 2-decimals currency, the value 1234 will result in EUR 12.34 KWD is a 3-decimals currency, the value 1234 will result in KWD 1.234 JPY is a zero-decimal currency, the value 1234 will result in JPY 1234</summary>
    [JsonProperty("shippingCost")]
    public long? ShippingCost { get; set; }

    /// <summary>Amount in the smallest currency unit, i.e.: EUR is a 2-decimals currency, the value 1234 will result in EUR 12.34 KWD is a 3-decimals currency, the value 1234 will result in KWD 1.234 JPY is a zero-decimal currency, the value 1234 will result in JPY 1234</summary>
    [JsonProperty("shippingCostTax")]
    public long? ShippingCostTax { get; set; }
}
