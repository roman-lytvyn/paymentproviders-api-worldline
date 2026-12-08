using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class PaymentProduct3208SpecificInput
{
    /// <summary>This field indicates the finance code provided by the merchant after the buyer has selected the proper financing option.</summary>
    [JsonProperty("merchantFinanceCode")]
    public string? MerchantFinanceCode { get; set; }
}
