using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class IncrementAuthorizationRequest
{
    /// <summary>Object containing amount and ISO currency code attributes</summary>
    [JsonProperty("amountOfMoney")]
    public AmountOfMoney? AmountOfMoney { get; set; }
}
