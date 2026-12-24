using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class SurchargeRate
{
    /// <summary>A percentage rate defined on a merchant's configuration used in the calculation of a surcharge amount.</summary>
    [JsonProperty("adValoremRate")]
    public decimal? AdValoremRate { get; set; }

    /// <summary>A specific, fixed rate in cents defined on a merchant's configuration that is used in the calculation of a surcharge amount.</summary>
    [JsonProperty("specificRate")]
    public long? SpecificRate { get; set; }

    /// <summary>The name of the applicable surcharge rates for the relevant payment product</summary>
    [JsonProperty("surchargeProductTypeId")]
    public string? SurchargeProductTypeId { get; set; }

    /// <summary>A specific version identifier of the surcharge rates as applied for this request</summary>
    [JsonProperty("surchargeProductTypeVersion")]
    public string? SurchargeProductTypeVersion { get; set; }
}
