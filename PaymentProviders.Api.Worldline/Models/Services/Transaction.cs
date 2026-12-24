using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class Transaction
{
    /// <summary>Object containing amount and ISO currency code attributes</summary>
    [JsonProperty("amount")]
    public AmountOfMoney? Amount { get; set; }
}
