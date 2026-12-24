using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentContext
{
    /// <summary>Object containing amount and ISO currency code attributes</summary>
    [JsonProperty("amountOfMoney")]
    public AmountOfMoney? AmountOfMoney { get; set; }

    /// <summary>The country the payment takes place in</summary>
    [JsonProperty("countryCode")]
    public string? CountryCode { get; set; }

    /// <summary>True if the payment is recurring</summary>
    [JsonProperty("isRecurring")]
    public bool? IsRecurring { get; set; }
}
