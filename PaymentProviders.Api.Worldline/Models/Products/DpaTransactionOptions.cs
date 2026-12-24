using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class DpaTransactionOptions
{
    /// <summary>Merchant’s 3DS input data. Conditionality: Must be supplied if 3DS is to be performed by SRC System.</summary>
    [JsonProperty("threeDsInputData")]
    public ThreeDsInputData? ThreeDsInputData { get; set; }
}
