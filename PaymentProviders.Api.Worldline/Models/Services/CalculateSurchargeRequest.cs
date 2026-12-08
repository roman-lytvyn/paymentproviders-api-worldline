using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CalculateSurchargeRequest
{
    /// <summary>Object containing amount and ISO currency code attributes</summary>
    [JsonProperty("amountOfMoney")]
    public AmountOfMoney? AmountOfMoney { get; set; }

    /// <summary>Contains elements from which card number can be obtained.</summary>
    [JsonProperty("cardSource")]
    public CardSource? CardSource { get; set; }
}
