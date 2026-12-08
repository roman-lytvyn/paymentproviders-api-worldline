using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class GiftCardPurchase
{
    /// <summary>Object containing amount and ISO currency code attributes</summary>
    [JsonProperty("amountOfMoney")]
    public AmountOfMoney? AmountOfMoney { get; set; }

    /// <summary>Number of gift cards that are purchased through this transaction</summary>
    [JsonProperty("numberOfGiftCards")]
    public long? NumberOfGiftCards { get; set; }
}
