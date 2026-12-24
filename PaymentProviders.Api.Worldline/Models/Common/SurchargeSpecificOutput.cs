using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class SurchargeSpecificOutput
{
    /// <summary>The surcharge mode applied to an order.</summary>
    [JsonProperty("mode")]
    public string? Mode { get; set; }

    /// <summary>The surcharge amount of money applied to an order.</summary>
    [JsonProperty("surchargeAmount")]
    public AmountOfMoney? SurchargeAmount { get; set; }

    /// <summary>A summary of surcharge details used in the calculation of the surcharge amount. Null if result = NO_SURCHARGE</summary>
    [JsonProperty("surchargeRate")]
    public SurchargeRate? SurchargeRate { get; set; }
}
