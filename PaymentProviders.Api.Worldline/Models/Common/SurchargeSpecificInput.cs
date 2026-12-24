using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class SurchargeSpecificInput
{
    /// <summary>The surcharge mode to be applied to an order.</summary>
    [JsonProperty("mode")]
    public string? Mode { get; set; }

    /// <summary>The surcharge amount of money to be applied to an order given that the merchant is in pass-through mode.</summary>
    [JsonProperty("surchargeAmount")]
    public AmountOfMoney? SurchargeAmount { get; set; }
}
