using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProduct3013SpecificInput
{
    /// <summary>An identifier that refers to the public tender</summary>
    [JsonProperty("marketNumber")]
    public string? MarketNumber { get; set; }

    /// <summary>An identifier allocated by the government</summary>
    [JsonProperty("purchasingBuyerReference1")]
    public string? PurchasingBuyerReference1 { get; set; }

    /// <summary>An identifier allocated by the government</summary>
    [JsonProperty("purchasingBuyerReference2")]
    public string? PurchasingBuyerReference2 { get; set; }
}
