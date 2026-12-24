using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class AmountOfMoney
{
    /// <summary>Amount in the smallest currency unit, i.e.: EUR is a 2-decimals currency, the value 1234 will result in EUR 12.34 KWD is a 3-decimals currency, the value 1234 will result in KWD 1.234 JPY is a zero-decimal currency, the value 1234 will result in JPY 1234</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Three-letter ISO currency code representing the currency for the amount</summary>
    [JsonProperty("currencyCode")]
    public string? CurrencyCode { get; set; }
}
