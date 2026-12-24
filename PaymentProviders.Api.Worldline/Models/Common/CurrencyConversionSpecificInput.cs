using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class CurrencyConversionSpecificInput
{
    /// <summary>Indicates if this transaction is Dynamic Currency Conversion (DCC) enabled. true - Dynamic Currency Conversion (DCC) is enabled in this transaction. false - Dynamic Currency Conversion (DCC) is disabled in this transaction. The default value for this property is false.</summary>
    [JsonProperty("dccEnabled")]
    public bool? DccEnabled { get; set; }
}
